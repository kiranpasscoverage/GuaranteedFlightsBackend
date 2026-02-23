using Domain.DTO.Response;
using Domain.DTO.User;
using Domain.Enum;
using Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Repository.Interface;
using Services.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;



namespace Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;
        private readonly IRoleRepository _roleRepository;
        private readonly IEmailService _emailService;

        public UserService(
            UserManager<User> userManager,
            IConfiguration configuration,
            IUserRepository userRepository,
            ILogger<UserService> logger,
            IRoleRepository roleRepository,
            IEmailService emailService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _userRepository = userRepository;
            _logger = logger;
            _roleRepository = roleRepository;
            _emailService = emailService;
        }

        /// <summary>
        ///  Authenticate the user using their username and password credentials.
        /// </summary>
        /// <param name="loginInputDTO"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AuthenticateUser(LoginInputDTO loginInputDTO)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(loginInputDTO.Email);
                if (user == null)
                {
                    _logger.LogWarning("User not found with email: {Email}", loginInputDTO.Email);
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "User is not found with given credentials",
                        Status = Status.Error,
                        StatusCode = 404 // Not Found
                    };
                }

                var roleType = await _userRepository.GetRoleByUsername(user.UserName);
                if (roleType == null)
                {
                    _logger.LogWarning("Role not found for user: {UserName}", user.UserName);
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "User role not found",
                        Status = Status.Error,
                        StatusCode = 403 // Forbidden
                    };
                }

                var passwordValid = await _userManager.CheckPasswordAsync(user, loginInputDTO.Password);
                if (!passwordValid)
                {
                    _logger.LogWarning("Invalid password for user: {UserName}", user.UserName);
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Invalid password",
                        Status = Status.Error,
                        StatusCode = 401 // Unauthorized
                    };
                }
                
                // Check if email is confirmed
                if (!user.TwoFactorEnabled)
                {
                    _logger.LogWarning("Email not confirmed for user: {UserName}", user.UserName);
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Email is not verified. Please check your inbox and confirm your email before logging in.",
                        Status = Status.Error,
                        StatusCode = 403 // Forbidden
                    };
                }

                // Checking if User is Active or Inactive
                if (!user.IsActive)
                {
                    _logger.LogWarning("User is Inactive: {UserName}", user.UserName);
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "User is Inactive.",
                        Status = Status.Error,
                        StatusCode = 403 // Forbidden
                    };
                }

                var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, roleType),
            new("FirstName", user.FirstName),
            new("LastName", user.LastName),
            new("Gender", user.Gender)
        };

                if (!double.TryParse(_configuration.GetSection("JWT").GetSection("ExpirationSection").Value, out var expirationMinutes))
                {
                    _logger.LogError("Invalid expiration time in configuration.");
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Configuration error",
                        Status = Status.Error,
                        StatusCode = 500 // Internal Server Error
                    };
                }

                var expirationTime = loginInputDTO.keepMeSignIn ? TimeSpan.FromDays(7) : TimeSpan.FromMinutes(expirationMinutes);
                var token = GenerateJwtToken(claims, expirationTime);

                return new ResponseModel
                {
                    Data = new
                    {
                        token,
                        user.UserName,
                        user.Email,
                        user.MobileNumber,
                        user.Id,
                        roleType
                    },
                    Message = "Successfully retrieved user details",
                    Status = Status.Success,
                    StatusCode = 200 // OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while authenticating user.");
                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500 // Internal Server Error
                };
            }
        }


        /// <summary>
        /// Generate a token to authorize the user and establish a session.
        /// </summary>
        /// <param name="claims"></param>
        /// <param name="expirationTime"></param>
        /// <returns></returns>
        private string GenerateJwtToken(IEnumerable<Claim> claims, TimeSpan expirationTime)
        {
            try
            {

                var signinKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]));

                var token = new JwtSecurityToken(
                    issuer: _configuration["JWT:Issuer"],
                    audience: _configuration["JWT:Audience"],
                     claims: claims,
                     expires: DateTime.UtcNow.Add(expirationTime),
                    //expires: DateTime.UtcNow.AddDays(1),
                    signingCredentials: new SigningCredentials(signinKey, SecurityAlgorithms.HmacSha256)
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserService while executing the GenerateJwtToken function.", ex);

                return "Internal Server Error.";
            }
        }

        /// <summary>
        /// Retrieving the user data from it's ID (GUID)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetUserDetailsById(Guid id)
        {
            try
            {
                var user = await _userRepository.GetUserById(id);

                if (user == null)
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "No user found with the given Id (GUID).",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }

                var response = new ResponseModel
                {
                    Data = new UserDTO
                    {
                        UserId = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Gender = user.Gender,
                        DateOfBirth = user.DateOfBirth,
                        UserName = user.UserName,
                        EmailId = user.Email,
                        MobileNumber = user.MobileNumber,
                        IsDeleted = user.IsDeleted
                    },

                    Message = "User details retrieved successfully.",
                    Status = Status.Success,
                    StatusCode = 200
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the GetUserDetailsById function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Deleting the User with provided id from the user table
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DeleteUser(Guid id)
        {
            try
            {
                var isDelete = await _userRepository.DeleteUser(id);

                return new ResponseModel
                {
                    Data = isDelete,
                    Message = "User with give Id successfully deleted from the table.",
                    Status = Status.Success,
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the DeleteUser function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Updating the user details of provided ID in the user table.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userUpdatedDTO"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateUser(Guid id, UserUpdatedDTO userUpdatedDTO)
        {
            try
            {
                var user = await _userRepository.GetUserById(id);

                if (user == null)
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = $"User with given ID not found in the system.",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
                else
                {
                    user.UserName = userUpdatedDTO.UserName;
                    user.Email = userUpdatedDTO.EmailId;
                    user.MobileNumber = userUpdatedDTO.MobileNumber;
                    user.FirstName = userUpdatedDTO.FirstName;
                    user.LastName = userUpdatedDTO.LastName;
                    user.Gender = userUpdatedDTO.Gender;
                    user.DateOfBirth = userUpdatedDTO.DateOfBirth;
                   // user.IsActive = userUpdatedDTO.IsActive;

                    var response = await _userRepository.UpdateUser(user);

                    return new ResponseModel
                    {
                        Data = response,
                        Message = $"User with this username: {user.UserName}, updated successfully",
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the UpdateUser function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Add the new user in  the database
        /// </summary>
        /// <param name="addUserDTO"></param>
        /// <returns></returns>
      
  public async Task<ResponseModel> AddUser(AddUserDTO addUserDTO)
        {
            try
            {
                var isEmailExist = await _userManager.Users.AnyAsync(u => u.Email == addUserDTO.EmailId && !u.IsDeleted);

                if (!isEmailExist)
                {
                    if (addUserDTO.RoleName == "Traveler" || addUserDTO.RoleName == "Supervisor" || addUserDTO.RoleName == "Admin")
                    {
                        var roleId = await _roleRepository.GetRoleIdByRoleName(addUserDTO.RoleName);
                        var confirmationToken = Guid.NewGuid().ToString();

                        var user = new User
                        {
                            FirstName = addUserDTO.FirstName,
                            LastName = addUserDTO.LastName,
                            Gender = addUserDTO.Gender,
                            DateOfBirth = addUserDTO.DateOfBirth,
                            PasswordHash = addUserDTO.Password,
                            UserName = addUserDTO.UserName,
                            Email = addUserDTO.EmailId,
                            Telephone = addUserDTO.Telephone,
                            RoleId = roleId,
                            MobileNumber = addUserDTO.MobileNumber,
                            IsDeleted = false,
                            PhoneNumber = confirmationToken.ToString(),
                            TwoFactorEnabled = false,
                            IsActive=true
                        };

                        var claims = new List<Claim>

            { new(ClaimTypes.Name, user.UserName) };

                        var output = await _userRepository.CreateUser(user, addUserDTO.Password);

                        if (output.Data is bool success && success)
                        {
                            var expirationMinutes = double.Parse(_configuration.GetSection("JWT").GetSection("ExpirationMinutes").Value);
                            var expirationTime = TimeSpan.FromMinutes(expirationMinutes);
                            var token = GenerateJwtToken(claims, expirationTime);



                            //user.EmailConfirmationToken = confirmationToken;
                            //user.IsEmailConfirmed = false;
                            //await _userRepository.UpdateUser(user); // Save token to DB

                            // Build confirmation link
                            // var confirmationUrl = $"{_configuration["App:BaseUrl"]}/api/user/confirm-email?email={Uri.EscapeDataString(user.Email)}&token={confirmationToken.ToString()}";
                            var confirmationUrl = $"{_configuration["App:BaseUrl"]}welcomepage?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(confirmationToken)}";
                            // Send confirmation email
                            var rslt = _emailService.SendEmail(
    user.Email,
    "Confirm Your Email – Welcome to Guaranteed Flights",
    $@"
    <html>
    <head>
        <style>
            .email-container {{
                font-family: Arial, sans-serif;
                background-color: #f4f4f4;
                padding: 30px;
                color: #333;
            }}
            .email-box {{
                background-color: #ffffff;
                border-radius: 8px;
                padding: 40px;
                max-width: 600px;
                margin: auto;
                box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
            }}
            .button {{
                display: inline-block;
                margin-top: 20px;
                padding: 12px 24px;
                background-color: #4CAF50;
                color: white;
                text-decoration: none;
                border-radius: 6px;
                font-weight: bold;
            }}
            .footer {{
                margin-top: 40px;
                font-size: 12px;
                color: #777;
                text-align: center;
            }}
        </style>
    </head>
    <body>
        <div class='email-container'>
            <div class='email-box'>
                <h2>Welcome to Guaranteed Flights!</h2>
                <p>Hi {user.FirstName + " " + user.LastName},</p>
                <p>Thank you for registering with us. Please confirm your email address to activate your account and get started.</p>
                <a href='{confirmationUrl}' class='button'>Confirm Email</a>
                <p>If the button above doesn't work, you can also confirm by clicking the link below:</p>
                <p><a href='{confirmationUrl}'>{confirmationUrl}</a></p>
                <div class='footer'>
                    <p>If you did not sign up for this account, you can safely ignore this email.</p>
                    <p>© {DateTime.Now.Year} Passcoverage. All rights reserved.</p>
                </div>
            </div>
        </div>
    </body>
    </html>"
);


                            return new ResponseModel
                            {
                                Data = new
                                {
                                    token,
                                    user.Id,
                                    user.Email,
                                    user.MobileNumber
                                },
                                Message = "User added successfully.",
                                Status = Status.Success,
                                StatusCode = 200
                            };

                            
                                

                                // ...existing code for returning response...
                            
                        }
                        else
                        {
                            return new ResponseModel
                            {
                                Data = null,
                                Message = output.Message ?? "Failed to create user. Please check the provided data.",
                                Status = Status.Error,
                                StatusCode = output.StatusCode
                            };
                        }
                    }
                    else
                    {
                        return new ResponseModel
                        {
                            Data = null,
                            Message = "Invalid user role dismissed the operation",
                            Status = Status.Error,
                            StatusCode = 400
                        };
                    }
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Email is already exist.",
                        Status = Status.Error,
                        StatusCode = 409
                    };
                }
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the AddUser function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }
            /// <summary>
            /// Sending the token via email
            /// </summary>
            /// <param name="emailID"></param>
            /// <returns></returns>
            public async Task<User> FindByEmailID(string emailID)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(emailID);
                if (user == null)
                {
                    _logger.LogError("No email found with this id");
                    return null;
                }
                else
                {
                    _logger.LogError("email found with this id");
                    return user;
                }


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the FindByEmailID function.");
                return null;
            }
        }

        /// <summary>
        /// Reseting the password by token
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ResetPassword(ResetPasswordDTO model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    var isUserExist = IdentityResult.Failed(new IdentityError { Description = "User not found with this email." });

                    return new ResponseModel()
                    {
                        Data = isUserExist,
                        Message = "Please check email you provided,user not found with this email",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }

                var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
                if (result.Succeeded)
                {
                    return new ResponseModel()
                    {
                        Data = user.UserName,
                        Message = "Password changes successfully",
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel()
                    {
                        Data = null,
                        Message = "Token has expired",
                        Status = Status.Error,
                        StatusCode = 401
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the ResetPassword function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };

            }
        }

        /// <summary>
        /// Add the traveler data
        /// </summary>
        /// <param name="addUserDTO"></param>
        /// <returns></returns>
        public async Task<User> AutoSignupTraveler(AutoSignupDTO addUserDTO)
        {
            try
            {
                var roleId = await _roleRepository.GetRoleIdByRoleName("Traveler");

                if (roleId != null)
                {
                    var user = new User()
                    {
                        FirstName = addUserDTO.FirstName,
                        LastName = addUserDTO.LastName,
                        Gender = addUserDTO.Gender,
                        DateOfBirth = addUserDTO.DateOfBirth,
                        UserName = addUserDTO.UserName,
                        Email = addUserDTO.EmailId,
                        Telephone = addUserDTO.Telephone,
                        RoleId = roleId,
                        MobileNumber = addUserDTO.MobileNumber,
                        IsDeleted = addUserDTO.IsDeleted
                    };

                    var result = await _userRepository.AddTravelerDetails(user);

                    return result;
                }
                else
                {
                    _logger.LogError("Traveler already exist with this Id");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the AddTravellerDetails function.");
                return null;
            }
        }

        /// <summary>
        /// To check username exsit or not
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<User> FindByUserID(string userName)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(userName);

                if (user == null)
                {
                    _logger.LogError("user not exist");
                    return user;
                }
                else
                {
                    _logger.LogError("user exist");
                    return user;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the FindByUserID function.");

                return null;
            }
        }


        /// <summary>
        /// Sending the token via email
        /// </summary>
        /// <param name="emailID"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SentLinkResetPassword(string emailID)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(emailID);
                if (user == null)
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Email is not found,Recheck it again",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = $"{_configuration.GetSection("ResetToken")["ResetUrl"]}?email={Uri.EscapeDataString(emailID)}&token={token}";

                var emailSent = _emailService.SendEmail(
    user.Email,
    "Reset your password",
    $@"
    <html>
    <head>
      <style>
        body {{
          background: #f9f9f9;
          font-family: Arial, sans-serif;
          color: #222;
          margin: 0;
          padding: 0;
        }}
        .container {{
          max-width: 500px;
          margin: 40px auto;
          background: #fff;
          border-radius: 8px;
          box-shadow: 0 2px 8px rgba(0,0,0,0.07);
          padding: 40px 30px 30px 30px;
          text-align: center;
        }}
        h2 {{
          font-size: 2rem;
          margin-bottom: 18px;
          font-weight: bold;
          color: #222;
        }}
        p {{
          font-size: 1rem;
          color: #444;
          margin-bottom: 30px;
        }}
        .button {{
          display: inline-block;
          background: #00253C;
          color: #fff !important;
          text-decoration: none;
          padding: 16px 0;
          width: 100%;
          border-radius: 6px;
          font-size: 1.1rem;
          font-weight: bold;
          margin-bottom: 10px;
          transition: background 0.2s;
        }}
        .button:hover {{
          background: #001a29;
        }}
        .footer {{
          margin-top: 30px;
          font-size: 0.9rem;
          color: #888;
        }}
      </style>
    </head>
    <body>
      <div class='container'>
        <h2>Reset your password</h2>
        <p>
          Need to reset your password? No problem! Just click the button below and you’ll be on your way.<br>
          If you did not make this request, please ignore this email.
        </p>
        <a href='{callbackUrl}' class='button'>Reset your password</a>
      </div>
    </body>
    </html>
    "
);
                return new ResponseModel
                {
                    Data = emailSent,
                    Message = "Reset password link is sent successfully",
                    Status = Status.Success,
                    StatusCode = 200
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserService while executing the FindByEmailID function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }


        /// <summary>
        /// getting all users by default,
        /// filters by the roles 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<PaginatedResponseDTO<UserDTO>> GetAllUsers(int pageNumber, int pageSize, string role)
        {
            try
            {
                var (users, totalCount) = await _userRepository.GetAllUsers(role, pageNumber, pageSize);

                if (totalCount != 0)
                {
                    var userDTOs = users.Select(u => new UserDTO
                    {
                        UserId = u.Id,
                        Telephone = u.Telephone,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Gender = u.Gender,
                        DateOfBirth = u.DateOfBirth,
                        UserName = u.UserName,
                        EmailId = u.Email,
                        MobileNumber = u.MobileNumber,
                        IsDeleted = u.IsDeleted,
                        IsActive=u.IsActive
                    }).ToList();

                    return new PaginatedResponseDTO<UserDTO>
                    {
                        Data = userDTOs,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalCount = totalCount
                    };
                }
                else
                {
                    return new PaginatedResponseDTO<UserDTO>
                    {
                        Data = null,
                        PageNumber = 0,
                        PageSize = 0,
                        TotalCount = 0
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("There was an error encountered in the UserService while executing the GetAllUsers function.", ex);
            }
        }

        /// <summary>
        /// Redirecting the user to the reset password page
        /// </summary>
        /// <param name="emailID"></param>
        /// <returns></returns>
        public string LinkResetPasswordAfterBooking(string email)
        {
            try
            {
                var user = _userManager.FindByEmailAsync(email).Result;
                if (user == null)
                {
                    return null;
                }

                var token = _userManager.GeneratePasswordResetTokenAsync(user).Result;
                var callbackUrl = $"{_configuration.GetSection("ResetToken")["ResetUrl"]}?email={Uri.EscapeDataString(email)}&token={token}";
                return callbackUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There was an error generating the password reset link.");
                return null;
            }
        }


            public async Task<ResponseModel> ConfirmEmail(string email, string token)
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                    return new ResponseModel { Status = Status.Error, StatusCode = 404, Message = "User not found" };

                if (user.TwoFactorEnabled)
                    return new ResponseModel { Status = Status.Success, StatusCode = 200, Message = "Email already confirmed" };

                if (user.PhoneNumber == token)
                {
                    user.TwoFactorEnabled = true;
                    //user.EmailConfirmationToken = null;
                    await _userRepository.UpdateUser(user);
                    return new ResponseModel { Status = Status.Success, StatusCode = 200, Message = "Email confirmed successfully" };
                }
                else
                {
                    return new ResponseModel { Status = Status.Error, StatusCode = 400, Message = "Invalid confirmation token" };
                }
            }

    }
}


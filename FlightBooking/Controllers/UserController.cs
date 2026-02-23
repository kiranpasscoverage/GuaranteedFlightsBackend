using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Domain.Enum;
using Domain.DTO.Response;
using Domain.DTO.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace FlightBooking.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        private readonly IConfiguration _configuration;
     
        public UserController(
            IUserService userService,
            ILogger<UserController> logger,
            IConfiguration configuration
           )
        {
            _userService = userService;
            _logger = logger;
            _configuration = configuration;  
        }

        /// <summary>
        ///  API for Log in the user into the application.
        /// </summary>
        /// <param name="loginInputDTO"></param>
        /// <returns></returns>
        [HttpPost("Login")]
        public async Task<ResponseModel> Login([FromBody] LoginInputDTO loginInputDTO)
        {
            try
            {
                var result = await _userService.AuthenticateUser(loginInputDTO);

                if (result != null)
                {
                    return result;
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Invalid credential provided by the user.",
                        Status = Status.Error,
                        StatusCode = 401
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserController while executing the Login function.");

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
        /// API for getting the all supervisors records.
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [Route("GetAllUsers")]
        public async Task<ResponseModel> GetUsersData(int pageNumber, int pageSize, string role )
        {
            try
            {
                var userData = await _userService.GetAllUsers(pageNumber,pageSize,role);

                if (userData.Data != null)
                {
                    return new ResponseModel
                    {
                        Data = userData,
                        Message = "Successfully retrieved users data.",
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Error in getting users data , please check the userrole",
                        Status = Status.Error,
                        StatusCode = 400
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There was an error encountered in the UserController while executing the GetUsersData function.");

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
        /// API for getting the user by its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetUserById/{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Supervisor,Admin,Traveler")]
        public async Task<ResponseModel> GetUserById(Guid id)
        {
            try
            {
                var user = await _userService.GetUserDetailsById(id); 

                if (user != null)
                {
                    return user;
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Failed while getting user details by Id.",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserController while executing the GetUserById function.", ex);

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server error",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// API to delete user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles ="Admin")]
        [HttpDelete]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [Route("DeleteUser/{id}")]
        public async Task<ResponseModel> DeleteUser(Guid id)
        {
            try
            {
                var user = await _userService.GetUserDetailsById(id);

                if (user.Data != null)
                {

                    var deletedUser = await _userService.DeleteUser(id);

                    if (deletedUser != null)
                    {
                        return deletedUser;
                    }
                    else
                    {
                        return new ResponseModel
                        {
                            Data = null,
                            Message = "Error while deleting record of the user.",
                            Status = Status.Error,
                            StatusCode = 403
                        };
                    }
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "User is not found with this provided Id.",
                        Status = Status.Error,
                        StatusCode = 400
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserController while executing the DeleteUser function.", ex);

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server error",
                    Status = Status.Error,
                    StatusCode = 500
                };

            }
        }

        /// <summary>
        /// API for updating the user record in the system
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userUpdatedDTO"></param>
        /// <returns></returns>
       
        [HttpPut]
        [Route("UpdateUser/{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Traveler,Supervisor")]
        public async Task<ResponseModel> UpdateUser(Guid id, [FromBody] UserUpdatedDTO userUpdatedDTO)
        {
            try
            {
                var user = await _userService.UpdateUser(id, userUpdatedDTO);

                if (user != null)
                {
                    return user;
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        Message = "Could not found any user with that given Id.",
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserController while executing the UpdateUser function.", ex);

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// API for the adding the new user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
     
        [HttpPost]
        [Route("AddUser")]
        public async Task<ResponseModel> AddUser([FromBody] AddUserDTO user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var output = await _userService.AddUser(user);

                    if (output != null)
                    {
                        return output;
                    }
                    else
                    {
                        _logger.LogError("There is an error encountered in the UserController while executing the AddUser function (database).", output);

                        return new ResponseModel
                        {
                            Data = null,
                            Message = "Internal Server error.",
                            Status = Status.Error,
                            StatusCode = 500

                        };
                    }
                }
                _logger.LogWarning("Provide Proper Input in fields");
                return new ResponseModel
                {

                    Status = Status.Error,
                    Message = "Provide Proper Input in fields",
                    Data = null,
                    StatusCode = 500
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserController while executing the AddUser function.", ex);

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// API for the forgot-password 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("forgot-password")]
        public async Task<ResponseModel> ForgotPassword(ForgotPasswordDTO model)
        {
            try
            {
                var user = await _userService.SentLinkResetPassword(model.Email);
                if (user.Data != null)
                {
                    return new ResponseModel
                    {
                        Data = user,
                        Message = "Link send successfully",     
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Email is not found. Please recheck and try again.",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserController while executing the ForgotPassword function.", ex);

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Reset the password via token
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("reset-password")]
        public async Task<ResponseModel> ResetPassword(ResetPasswordDTO resetPasswordDTO)
        {
            try
            {
                var result = await _userService.ResetPassword(resetPasswordDTO);

                if (result.StatusCode == 200)
                {
                    return result;
                }
                else
                {
                    return new ResponseModel()
                    {
                        Data = null,
                        Message = result.Message,
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserController while executing the ResetPassword function.", ex);

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }

        }

        [HttpGet("confirm-email")]
        public async Task<ResponseModel> ConfirmEmail(string email, string token)
        {
            return await _userService.ConfirmEmail(email, token);
        }
    }
}




















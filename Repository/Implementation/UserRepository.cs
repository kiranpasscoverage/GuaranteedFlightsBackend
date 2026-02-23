using Domain.DTO.Response;
using Domain.Enum;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Repository.Interface;

namespace Repository.Implementation
{
    public partial class UserRepository : IUserRepository
    {

        private readonly UserManager<User> _userManager;
        private readonly ILogger<UserRepository> _logger;
        private readonly FlightDbContext _flightDbContext;
        private readonly IConfiguration _configuration;

        public UserRepository(UserManager<User> userManager, ILogger<UserRepository> logger, FlightDbContext flightDbContext, IConfiguration configuration)
        {
            _userManager = userManager;
            _logger = logger;
            _flightDbContext = flightDbContext;
            _configuration = configuration;
        }

        /// <summary>
        /// Get counts of user from the database.
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTotalUserCount()
        {
            try
            {
                var count = await _flightDbContext.Users
                    .Where(u => !u.IsDeleted)
                    .CountAsync();

                if (count > 0)
                {
                    return count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the UserRepository while executing GetTotalUserCount function");
                return 0;
            }
        }

        /// <summary>
        /// Retrieves a user by their username.
        /// </summary>
        /// <param name="username">The username of the user to retrieve.</param>
        /// <returns></returns>
        public async Task<User> GetUserByUsername(string username)
        {
            try
            {
                var result = await _userManager.FindByNameAsync(username);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing GetUserByUsername function.");
                return null;
            }
        }

        /// <summary>
        /// Creates a new user with the provided details.
        /// </summary>
        /// <param name="user">The user object to create.</param>
        /// <param name="password">The password for the new user.</param>
        /// <returns>.</returns>
        public async Task<ResponseModel> CreateUser(User user, string password)
        {
            try
            {
                var result = await _userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var duplicateUserError = result.Errors.FirstOrDefault(e => e.Code == "DuplicateUserName");

                    if (duplicateUserError != null)
                    {
                        // Output the duplicate username error
                        Console.WriteLine($"Error: {duplicateUserError.Description}");
                        return new ResponseModel
                        {
                            Data = false,
                            Message = $"Username {user} is already exist.",
                            Status = Status.Error,
                            StatusCode = 409
                        };
                    }
                    else
                    {
                        // Output other errors if any
                        foreach (var error in result.Errors)
                        {
                            Console.WriteLine($"Error Code: {error.Code}");
                            Console.WriteLine($"Error Description: {error.Description}");
                        }
                    }
                }
                return new ResponseModel
                {
                    Data = result.Succeeded,
                    Message = "User added successfully.",
                    Status = Status.Success,
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing CreateUser function.");

                return new ResponseModel
                {
                    Data = false,
                    Message = "Failed in creating data ,format must be correct",
                    Status = Status.Error,
                    StatusCode = 400
                };
            }
        }
        /// <summary>
        /// Retrieves a supervisor by their ID.
        /// </summary>
        /// <param name="id">The ID of the supervisor to retrieve.</param>
        /// <returns></returns>
        public async Task<User> GetUserById(Guid id)
        {
            try
            {
                string myid = id.ToString();
                var output = await _userManager.FindByIdAsync(myid);

                if (output != null && !output.IsDeleted)
                {
                    return output;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing get user by id function.");
                return null;
            }
        }

        /// <summary>
        /// Deletes a supervisor by their ID.
        /// </summary>
        /// <param name="id">The ID of the supervisor to delete.</param>
        /// <returns></returns>
        public async Task<bool> DeleteUser(Guid id)
        {
            try
            {
                var user = await _flightDbContext.Users.FindAsync(id);

                if (user != null)
                {
                    user.IsDeleted = true;

                    await _flightDbContext.SaveChangesAsync();

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing DeleteUser function.");

                return false;
            }
        }

        /// <summary>
        /// Updates a supervisor.
        /// </summary>
        /// <param name="supervisor">The supervisor object to update.</param>
        /// <returns>A boolean value indicating the success or failure of the operation.</returns>
        /// 
        public async Task<bool> UpdateUser(User user)
        {
            try
            {
                user.UpdatedAt = DateTime.UtcNow;

                _flightDbContext.Update(user);
                await _flightDbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing UpdateUser function.");

                return false;
            }
        }

        /// <summary>
        /// Get user role details by using it's username.
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<string> GetRoleByUsername(string username)
        {
            try
            {
                if (username == "admin")
                {
                    #region 
                    // Temporary solution for now, may need to retrieve all records from AspNetUserRole and before that need to store the record in same table.
                    Dictionary<Guid, string>? adminRole = _flightDbContext.Roles.Where(x => x.Name.ToLower() == "admin").Select
                        (x => new Dictionary<Guid, string>
                        {
                            {x.Id, x.Name}
                        }).FirstOrDefault();

                    var adminRoleIdRes = from user in _flightDbContext.Users
                                         join userRoles in _flightDbContext.UserRoles
                                         on user.Id equals userRoles.UserId
                                         where userRoles.RoleId == adminRole.FirstOrDefault().Key
                                         select userRoles.RoleId;

                    var adminRoleId = await adminRoleIdRes.FirstOrDefaultAsync();

                    if (adminRoleId == adminRole.FirstOrDefault().Key)
                    {
                        return adminRole.FirstOrDefault().Value;
                    }
                    #endregion
                }

                var roleType = from user in _flightDbContext.Users
                               join role in _flightDbContext.Roles
                               on user.RoleId equals role.Id
                               where user.UserName == username
                               select role.Name;

                var response = await roleType.FirstOrDefaultAsync();

                if (response != null)
                {
                    return response;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing GetRoleByUsername function.");
                return "";
            }
        }

        /// <summary>
        /// Get the recently added traveler
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<object> GetRecentTravelers(Guid id)
        {
            try
            {
                if (id != Guid.Empty)
                {
                    var recentTravellers = await _flightDbContext.Users
                        .Where(u => u.RoleId == id)
                        .OrderByDescending(u => u.CreatedAt)
                        .Select(u => new
                        {
                            u.FirstName,
                            u.LastName,
                            u.UserName,
                            u.Gender,
                        })
                        .Take(5)
                        .ToListAsync();

                    var travellerCounts = _flightDbContext.Users
                        .Select(user => new
                        {
                            UserId = user.Id,
                            TravellerCount = _flightDbContext.Travelers
                                .Count(Traveler => Traveler.AssociatedUserId == user.Id)
                        })
                        .ToList();
                    return new
                    {
                        RecentTravellers = recentTravellers,
                        TotalTravellersCount = travellerCounts.Count
                    };
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing GetRecentTravelers function.");
                return null;
            }
        }

        /// <summary>
        /// Add the user of the type Traveler
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<User> AddTravelerDetails(User user)
        {
            try
            {
                var result = await _userManager.CreateAsync(user, _configuration["AutoSignupUserDetails:Passkey"]);
                var users = await _userManager.FindByEmailAsync(user.Email);

                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the UserRepository while executing AddTravelerDetails  function.");

                return null;
            }
        }

        /// <summary>
        /// getting all users bydefault,
        /// filters by the roles 
        /// </summary>
        /// <param name="role"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<(List<User>, int)> GetAllUsers(string role, int pageNumber, int pageSize)
        {
            var query = _flightDbContext.Users.AsQueryable();

            if (role != "All" && !string.IsNullOrEmpty(role))
            {
                var roleId = await _flightDbContext.Roles
                    .Where(x => x.Name == role)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();

                if (roleId != Guid.Empty)
                {
                    query = query.Where(u => u.RoleId == roleId && !u.IsDeleted);
                }
                else
                {
                    return (new List<User>(), 0);
                }
            }
            else if (role == "All")
            {
                query = query.Where(u => !u.IsDeleted);
            }
            else
            {
                return (new List<User>(), 0);
            }

            var totalCount = await query.CountAsync();

            var users = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (users, totalCount);
        }

        /// <summary>
        /// Getting count of
        /// the male and female
        /// according to the age groups
        /// of the traveler
        /// present in the records
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<List<User>> GetTopUsersAsync(int count)
        {
            return await _flightDbContext.Users.Take(count).ToListAsync();
        }
    }
}




using Domain.DTO.Response;
using Domain.Model;

namespace Repository.Interface
{
    public interface IUserRepository
    {
    
        /// <summary>
        /// Get counts of user from the database.
        /// </summary>
        /// <returns></returns>
        Task<int> GetTotalUserCount();

        /// <summary>
        /// Retrieves a supervisor by their ID.
        /// </summary>
        /// <param name="id">The ID of the supervisor to retrieve.</param>
        /// <returns></returns>
        Task<User> GetUserById(Guid id);

        /// <summary>
        /// Deletes a supervisor by their ID.
        /// </summary>
        /// <param name="id">The ID of the supervisor to delete.</param>
        /// <returns></returns>
        Task<bool> DeleteUser(Guid id);

        /// <summary>
        /// Updates a supervisor.
        /// </summary>
        /// <param name="supervisor">The supervisor object to update.</param>
        /// <returns>A boolean value indicating the success or failure of the operation.</returns>
        Task<bool> UpdateUser(User supervisor);

        /// <summary>
        /// Retrieves a user by their username.
        /// </summary>
        /// <param name="username">The username of the user to retrieve.</param>
        /// <returns></returns>
        Task<User> GetUserByUsername(string username);

        /// <summary>
        /// Creates a new user with the provided details.
        /// </summary>
        /// <param name="user">The user object to create.</param>
        /// <param name="password">The password for the new user.</param>
        /// <returns></returns>

        Task<ResponseModel> CreateUser(User user, string password);
        /// <summary>
        /// Get user role details by using it's username.
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        Task<string> GetRoleByUsername(string username);

        /// <summary>
        ///  Get all recent travelers and count of all travelers
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<object> GetRecentTravelers(Guid id);

        /// <summary>
        /// Add user of the Traveler type
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<User> AddTravelerDetails(User user);

        /// <summary>
        /// getting all users by default,
        /// filters by the roles 
        /// </summary>
        /// <param name="role"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<(List<User>,int)> GetAllUsers(string role, int pageNumber, int pageSize);

        /// <summary>
        /// Getting count of
        /// the male and female
        /// according to the age groups
        /// of the traveler
        /// present in the records
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<List<User>> GetTopUsersAsync(int count);

    }

}


using Domain.DTO.Response;
using Domain.DTO.User;
using Domain.Model;

namespace Services.Interface
{
    public interface IUserService
    {
        /// <summary>
        ///  Authenticate the user using their username and password credentials.
        /// </summary>
        /// <param name="loginInputDTO"></param>
        /// <returns></returns>
        Task<ResponseModel> AuthenticateUser(LoginInputDTO loginInputDTO);

        /// <summary>
        /// Retrieving the user data from it's ID (GUID)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ResponseModel> GetUserDetailsById(Guid id);

        /// <summary>
        /// Updating the user details of provided ID in the user table.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userUpdatedDTO"></param>
        /// <returns></returns>
        Task<ResponseModel> UpdateUser(Guid id, UserUpdatedDTO userUpdatedDTO);

        /// <summary>
        /// Deleting the User with provided id from the user table
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ResponseModel> DeleteUser(Guid id);

        /// <summary>
        /// Add the new user in  the database
        /// </summary>
        /// <param name="addSuperVisorDTO"></param>
        /// <returns></returns>
        Task<ResponseModel> AddUser(AddUserDTO addDTO);

        /// <summary>
        /// Check weather email is exist or not
        /// </summary>
        /// <param name="emailID"></param>
        /// <returns></returns>
        Task<User> FindByEmailID(string emailID);

        /// <summary>
        /// Reseting password via token
        /// </summary>
        /// <param name="resetPasswordDTO"></param>
        /// <returns></returns>
        Task<ResponseModel> ResetPassword(ResetPasswordDTO resetPasswordDTO);

        /// <summary>
        /// Add the Traveler details 
        /// </summary>
        /// <param name="addUserDTO"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<User> AutoSignupTraveler(AutoSignupDTO addTravelerDTO);

        /// <summary>
        /// To check username exsit or not
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        Task<User> FindByUserID(string userName);

        /// <summary>
        /// sent a link for reset password  
        /// </summary>
        /// <param name="emailID"></param>
        /// <returns></returns>
        Task<ResponseModel> SentLinkResetPassword(string emailID);

        /// <summary>
        /// getting all users by default,
        /// filters by the roles 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        Task<PaginatedResponseDTO<UserDTO>> GetAllUsers(int pageNumber, int pageSize, string role);

        /// <summary>
        /// Redirecting the user to reset password page
        /// </summary>
        /// <param name="emailID"></param>
        /// <returns></returns>
        public string LinkResetPasswordAfterBooking(string emailId);

       Task<ResponseModel> ConfirmEmail(string email, string token);
    }
       
}

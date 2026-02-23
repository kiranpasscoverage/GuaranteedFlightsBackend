using Domain.DTO.AdminDashboard;
using Domain.DTO.Response;

namespace Services.Interface
{
    public interface IAdminDashboardService
    {
        /// <summary>
        /// Get monthly payments status count 
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        Task<ResponseModel> GetBookingStatusCounts(DateTime date);

        /// <summary>
        /// Get the details of the 5 recently added travelers
        /// </summary>
        /// <returns></returns>
        Task<ResponseModel> GetTop5RecentlyBookedUsers(string roleName);

        /// <summary>
        /// Getting count of
        /// the male and female
        /// according to the age groups
        /// of the traveler
        /// present in the records
        /// </summary>
        /// <returns></returns>
        Task<List<DemographicsData>> GetDemographicsData();
    }

}


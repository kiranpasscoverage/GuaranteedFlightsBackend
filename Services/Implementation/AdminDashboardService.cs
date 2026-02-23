using Domain.DTO.AdminDashboard;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Services.Interface;

namespace Services.Implementation
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly ILogger<AdminDashboardService> _logger;
        private readonly IPaymentTransactionsRepository _paymentTransactionsRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRepository _userRepository;

        public AdminDashboardService(
            ILogger<AdminDashboardService> logger,
            IPaymentTransactionsRepository paymentTransactionsRepository,
            IRoleRepository roleRepository,
            IUserRepository userRepository)
        {
            _logger = logger;
            _paymentTransactionsRepository = paymentTransactionsRepository;
            _roleRepository = roleRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Get monthly payments status count 
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetBookingStatusCounts(DateTime date)
        {
            try
            {

                var bookingStatusCount = await _paymentTransactionsRepository.GetBookingStatusCounts(date);

                if (bookingStatusCount != null)
                {

                    return new ResponseModel
                    {
                        Data = bookingStatusCount,
                        Message = " status counts calculated successfully.",
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "There is error while calculating the paymentTransactions.",
                        Status = Status.Error,
                        StatusCode = 500
                    };
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred encountered in the AdminDashboardService while executing the MonthlyStatusCounts function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal server error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Get the details of the 5 recently added travelers
        /// </summary>
        /// <param name="rolename"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetTop5RecentlyBookedUsers(string rolename)
        {
            try
            {
                Guid roleId = await _roleRepository.GetRoleIdByRoleName(rolename);

                var travelerData = await _userRepository.GetRecentTravelers(roleId);

                if (travelerData != null)
                {
                    return new ResponseModel
                    {
                        Data = travelerData,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "Successfully get recently booked data and total counts of travelers"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = travelerData,
                        Status = Status.Error,
                        StatusCode = 400,
                        Message = "There is an error while fetching the data of the recent travelers"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred encountered in the AdminDashboardService while executing the GetTop5RecentlyBookedUsers function.");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal server error",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Getting count of
        /// the male and female
        /// according to the age groups
        /// of the traveler
        /// present in the records
        /// </summary>
        /// <returns></returns>
        public async Task<List<DemographicsData>> GetDemographicsData()
        {
            try
            {
                var users = await _userRepository.GetTopUsersAsync(1000);

                var demographicsData = users.GroupBy(u => new
                {
                    AgeGroup = GetAgeGroup(u.DateOfBirth),
                    u.Gender
                })
                .Select(g => new
                {
                    g.Key.AgeGroup,
                    g.Key.Gender,
                    Count = g.Count()
                })
                .GroupBy(g => g.AgeGroup)
                .Select(g => new DemographicsData
                {
                    AgeGroup = g.Key,
                    Male = g.Where(x => x.Gender == "Male").Sum(x => x.Count),
                    Female = g.Where(x => x.Gender == "Female").Sum(x => x.Count)
                }).ToList();

                string GetAgeGroup(DateTime dateOfBirth)
                {
                    var age = DateTime.Now.Year - dateOfBirth.Year;
                    if (dateOfBirth > DateTime.Now.AddYears(-age)) age--;

                    if (age >= 18 && age <= 35) return "18-35";
                    if (age >= 36 && age <= 45) return "36-45";
                    if (age >= 46 && age <= 60) return "46-60";

                    return "60+";
                }
                return demographicsData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred encountered in the AdminDashboardService while executing the GetDemographicsData function.");
                return null;
            }
        }
    }

}



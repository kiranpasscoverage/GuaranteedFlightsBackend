using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Interface;
using Services.Interface;

namespace FlightBooking.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly ILogger<AdminDashboardController> _logger;
        private readonly IAdminDashboardService _adminDashboardService;
        private readonly IPaymentTransactionsRepository _paymentTransactionsRepository;


        public AdminDashboardController(
            IAdminDashboardService adminDashboardService,
            ILogger<AdminDashboardController> logger,
            IPaymentTransactionsRepository paymentTransactionsRepository)
        {
            _adminDashboardService = adminDashboardService;
            _logger = logger;
            _paymentTransactionsRepository=paymentTransactionsRepository;
        }

        /// <summary>
        /// Retrieve financial insights for the flight booking application.
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("FinancialStatistics")]
        public async Task<ResponseModel> FinancialStatistics(DateTime date)
        {
            try
            {
                var response = await _adminDashboardService.GetBookingStatusCounts(date);

                if (response.Status == Status.Success)
                {
                    return response;
                }
                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Error encountering while getting the data from payments.",
                        Data = null,
                        StatusCode = 500
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AdminDashboardController while executing the FinancialStatistics function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }



        /// <summary>
        /// Retrieve details of the top 5 recent travelers who utilized this platform.
        /// </summary>
        /// <returns></returns>
        [HttpGet("CurrentTravelers")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        public async Task<ResponseModel> CurrentTravelers(string roleName)
        {
            try
            {
                var response = await _adminDashboardService.GetTop5RecentlyBookedUsers(roleName);

                if (response.Status == Status.Success)
                {
                    return response;
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Operation failed due to invalid name passed in the system",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AdminDashboardController while executing the CurrentTravelers function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        ///  Getting the booking counts 
        /// monthly quarterly and yearly 
        /// with response of total booking count till date and gain & 
        /// loss percentage with trend
        /// </summary>
        /// <param name="period"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("BookingStatistics")]

        public async Task<ResponseModel> GetBookingStatistics(string period)
        {
            try
            {
                var response = await _paymentTransactionsRepository.GetBookingStatistics(period);
                if (response != null)
                {
                    return new ResponseModel
                    {
                        Data = response,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "Successfully fetched Bookings details in the response",
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Operation failed due to error while getting data",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AdminDashboardController while executing the GetBookingStatistic function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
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
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("DemographicsData")]
        public async Task<ResponseModel> GetDemographicsData()
        {
            try
            {
                var data = await _adminDashboardService.GetDemographicsData();
                if (data != null)
                {
                    return new ResponseModel
                    {
                        Data = data,
                        Status = Status.Success,
                        Message = "Getting the Demographic data successfully",
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "Operation failed due to error while getting data",
                        Status = Status.Error,
                        StatusCode = 500
                    };
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AdminDashboardController while executing the GetDemographicsData function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }
    }
}

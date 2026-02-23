using Domain.DTO.Payement;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Interface;
using Services.Interface;

namespace FlightBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminPaymentHistoryController : ControllerBase
    {
        private readonly ILogger<AdminPaymentHistoryController> _logger;
        private readonly IPaymentTransactionsRepository _PaymentTransactionsRepository;
        private readonly IAdminPaymentHistoryService _adminPaymentHistoryService;
        public AdminPaymentHistoryController(ILogger<AdminPaymentHistoryController> logger, IAdminPaymentHistoryService adminPaymentHistoryService, IPaymentTransactionsRepository paymentTransactionsRepository)
        {
            _logger = logger;
            _adminPaymentHistoryService = adminPaymentHistoryService;
            _PaymentTransactionsRepository = paymentTransactionsRepository;
        }

        /// <summary>
        /// Api endpoints for getting payments history 
        /// details via query parameters binding in the model
        /// PaymentHistoryInputDTO 
        /// </summary>
        /// <param name="paymentHistoryInputDTO"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor,Traveler")]
        [HttpGet("PaymentHistory")]
        public async Task<ResponseModel> GetPaymentTransactionHistory([FromQuery] PaymentHistoryInputDTO paymentHistoryInputDTO)
        {
            try
            {
                var result = await _adminPaymentHistoryService.GetPaymentHistoryDetails(paymentHistoryInputDTO);

                if (result.Data != null)
                {
                    return new ResponseModel
                    {
                        Data = result,
                        Message = "Successfully fetched payments details in the paginated response",
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "No records are found,please check name and date range",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AdminDashboardController while executing the GetPaymentTransactionHistory function.");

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
        /// Get total earnings with respect to month, year and quarter. and also provide a comparison of sales with privious month, year and quarter.  
        /// </summary>
        /// <param name="periodType"></param>
        /// <returns></returns>
        [HttpGet("Earnings")]
        public async Task<ResponseModel> GetEarningsHistory(string periodType)
        {
            try
            {
                var result = await _PaymentTransactionsRepository.GetEarnings(periodType);

                if (result != null)
                {
                    return new ResponseModel
                    {
                        Data = result,
                        Message = "Successfully fetched Earning details in the paginated response",
                        Status = Status.Success,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Message = "No records are found,please check periodType",
                        Status = Status.Error,
                        StatusCode = 404
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AdminDashboardController while executing the GetPaymentTransactionHistory function.");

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

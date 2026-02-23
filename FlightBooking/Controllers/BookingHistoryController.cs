using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;

namespace FlightBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingHistoryController : ControllerBase
    {
        private readonly IBookingHistoryService _bookingHistoryService;   
        private readonly ILogger<BookingHistoryController> _logger;   
        public BookingHistoryController(IBookingHistoryService bookingHistoryService,ILogger<BookingHistoryController> logger)
        {
            _bookingHistoryService=bookingHistoryService;
            _logger=logger;
        }
        /// <summary>
        /// Api endpoint for getting booking history based on the userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Traveler,Supervisor")]
        [HttpGet("{userId}")]
        public async Task<ResponseModel> GetBookingHistoryDetails(Guid  userId)
        {
            try
            {
                var flightDetails = await _bookingHistoryService.GetBookingDetails(userId);

                if (flightDetails.StatusCode == 200)
                {
                    return flightDetails;
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "User Id is not found in our records"
                    };
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex,"There is an error encountered in the BookingHistoryController while executing the GetBookingHistoryDetails function.");

                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error"
                };
            }
        }

        /// <summary>
        /// get booking details with payment status and booking status and also get the booking id from various traveler
        /// </summary>
        /// <param name="periodType"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("BookingDetailedReport")]
        public async Task<ResponseModel> GetBookingDetailedReport(string periodType, DateTime? startDate, DateTime? endDate, int pageNumber, int pageSize,Guid ? BookingId)
        {
            try
            {
                var bookingDetails = await _bookingHistoryService.GetBookingReport(periodType,startDate,endDate,pageNumber,pageSize,BookingId);

                if (bookingDetails.BookingDetails != null)
                {
                    return new ResponseModel
                    {
                        Data = bookingDetails,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "Booking Details Retrived Successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "Booking Details Retrived Failed"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the BookingHistoryController while executing the GetBookingDetailedReport function.");

                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error"
                };
            }
        }

    }
}

using Domain.DTO.FlightInspiration;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;
using Services.IAmadeusServices;

namespace FlightBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightInspirationController : ControllerBase
    {
        private readonly ILogger<FlightInspirationController> _logger;
        private readonly IFlightInspirationService _flightInspirationServices;
        public FlightInspirationController(ILogger<FlightInspirationController> logger, IFlightInspirationService flightInspirationServices)
        {
            _logger = logger;
            _flightInspirationServices = flightInspirationServices;
        }

        /// <summary>
        /// API for getting top destination of USA
        /// </summary>
        /// <returns></returns>
        [HttpPost("USATopDestination")]
        public async Task<ResponseModel> GetUSATopDestination([FromBody] DestinationInputDTO topDestinationRq)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields",
                        Data = null,
                        StatusCode = 500
                    };
                }

                var result = await _flightInspirationServices.GetTopUSALocation(topDestinationRq);

                return result;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightInspirationController while executing the GetUSATopDestination function.");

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
        ///  API for getting most bppked destination of USA
        /// </summary>
        /// <returns></returns>
        [HttpPost("MostBookedDestination")]
        public async Task<ResponseModel> MostBookedDestination(DestinationInputDTO topDestinationRq)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields.");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields.",
                        Data = null,
                        StatusCode = 500
                    };
                }
                var result = await _flightInspirationServices.MostBookedDestination(topDestinationRq);

                return result;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightInspirationController while executing the MostBookedDestination function.");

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

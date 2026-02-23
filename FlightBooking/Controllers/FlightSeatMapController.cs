using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;
using Services.IAmadeusServices;

namespace FlightBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightSeatMapController : ControllerBase
    {
        private readonly ILogger<FlightSeatMapController> _logger;
        private readonly IFlightSeatMapService _flightSeatMapServices;
        public FlightSeatMapController(ILogger<FlightSeatMapController> logger, IFlightSeatMapService flightSeatMapServices)
        {
            _logger = logger;
            _flightSeatMapServices = flightSeatMapServices;
        }

        /// <summary>
        /// API used for getting information of seat and layout for it
        /// </summary>
        /// <param name="flightSeatMapsDTO"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("FlightSeatMaps")]
        public async Task<ResponseModel> FlightSeatMaps([FromBody] dynamic flightSeatMapsDTO)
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

                var result = await _flightSeatMapServices.FlightSeatMaps(flightSeatMapsDTO);
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightSeatMapController while executing the FlightSeatMaps function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error",
                    Data = null,
                    StatusCode = 500
                };
            }
        }
    }
}

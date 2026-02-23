using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;
using Repository.Interface;
using Services.IAmadeusServices;

namespace FlightBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AirlineController : ControllerBase
    {  
        private readonly ILogger<AirlineController> _logger; 
        private readonly IAirlineService _airlineService;
        private readonly IAirLinesMastersRepository _airLinesMastersRepository;
        public AirlineController(ILogger<AirlineController> logger, IAirlineService airlineService, IAirLinesMastersRepository airLinesMastersRepositore)
        {
            _logger = logger;
            _airlineService = airlineService;
            _airLinesMastersRepository = airLinesMastersRepositore;
        }

        /// <summary>
        /// The Flight Check-in Links API simplifies the check-in process easy by providing a direct links to the airline check-in page. 
        /// When given an airline code, the API provides a list of online check-in URLs in the traveler's preferred language. 
        /// </summary>
        /// <param name="airlineCode"></param>
        /// <returns></returns>
        [HttpPost("WebCheckIn")]
        public async Task<ResponseModel> WebCheckIn(string airlineCode)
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

                var result = await _airlineService.WebCheckIn(airlineCode); 

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the Airlinecontroller while executing the WebCheckIn function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }


        [HttpGet("searchByIATA")]
        public IActionResult GetByAirlineCode([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Airline code is required.");

            try
            {
                var result = _airLinesMastersRepository.SearchByAirlineCode(code);
                if (result == null || result.Count == 0)
                    return NotFound("No airline found for the provided code.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetByAirlineCode API.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("getCityName")]
        public IActionResult GetCityByAirlineCode([FromQuery] string code)
        {
            try
            {
                var result = _airLinesMastersRepository.SearchByCityCode(code);
                if (result == null || result.Count == 0)
                    return NotFound("No airline found for the provided code.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetByAirlineCode API.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

    }
}

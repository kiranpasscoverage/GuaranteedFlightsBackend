using Domain.DTO.Airport;
using Domain.DTO.Response;
using Domain.Enum;
using FlightBooking.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Services.IAmadeusServices;

namespace FlightBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AirportController : ControllerBase
    {
        private readonly IAirportService _airportServices;
        private readonly ILogger<AirportController> _logger;
        private readonly HttpClient _httpClient;
        private readonly GeoLocationOptions _options;

        public AirportController(ILogger<AirportController> logger, IAirportService airportServices, HttpClient httpClient, IOptions<GeoLocationOptions> options)
        {
            _logger = logger;
            _airportServices = airportServices;
            _httpClient = httpClient;
            _options = options.Value;
        }

        /// <summary>
        /// Returns a list of airports and cities matching a given keyword.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("AirportSearch")]
        public async Task<ResponseModel> GetCityAirport(string query)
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
                var result = await _airportServices.AirportSearch(query);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirportController while executing the GetCityAirport function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500,
                };
            }
        }

        /// <summary>
        /// The Airport Nearest Relevant API finds the closest major airports to a starting point. 
        /// </summary>
        /// <param name="loactionCode"></param>
        /// <returns></returns>
        [HttpPost("NearestAirport")]
        public async Task<ResponseModel> GetNearestAirport(LoactionCodeInputDTO loactionCodeInputDTO)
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

                var result = await _airportServices.NearestAirport(loactionCodeInputDTO);
                return result;
            }
      
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirportController while executing the GetNearestAirport function");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        [HttpGet("get-location")]
        public async Task<IActionResult> GetLocation()
        {
            try
            {
                // Read provider URL from appsettings
                var response = await _httpClient.GetFromJsonAsync<dynamic>(_options.ProviderUrl);

                if (response == null)
                    return NotFound("Could not fetch location");

                return Ok(new
                {
                    latitude = response.latitude,
                    longitude = response.longitude
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching location: {ex.Message}");
            }
        }
    }
}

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
    public class TravelerController : ControllerBase
    {
        private readonly ITravelerService _travelerService;
        private readonly ILogger<TravelerController> _logger;
        public TravelerController(ITravelerService travelerService, ILogger<TravelerController> logger)
        {
            _travelerService = travelerService;
            _logger = logger;
        }
        /// <summary>
        /// Api endpoint for the get travelers data 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Traveler")]
        [HttpGet("GetTravellers")]
        public async Task<ResponseModel> GetTravelerDetails(Guid userId)
        {
            try
            {
                var result = await _travelerService.GetTravelerDetailByUserId(userId);

                if (result.StatusCode == 200)
                {
                    return result;
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        StatusCode = result.StatusCode,
                        Message = result.Message,
                        Status = result.Status,
                    };
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "There is an error encountered in the TravelerController while executing GetTravelerDetail function");

                return new ResponseModel
                {
                    Data = null,
                    Message = "Internal Server Error.",
                    Status = Status.Error,
                    StatusCode = 500
                };
            }
        }
    }
}

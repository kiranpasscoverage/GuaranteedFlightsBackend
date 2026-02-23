using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Services.Interface;

namespace Services.Implementation
{
    public class TravelerService : ITravelerService
    {
        private readonly ITravelerRepository _travelerRepository;
        private readonly ILogger<TravelerService> _logger;
        public TravelerService(ITravelerRepository travelerRepository, ILogger<TravelerService> logger)
        {
            _travelerRepository = travelerRepository;
            _logger = logger;
        }

        /// <summary>
        /// Get TravelerDetails by Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>

        public async Task<ResponseModel> GetTravelerDetailByUserId(Guid userId)
        {
            try
            {
                var details = await _travelerRepository.GetTravelersByUserId(userId);

                if (details != null)
                {
                    return new ResponseModel
                    {
                        Data = details,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "Fetching travelers data successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "No data found behalf of this userId"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the TravelerService while executing GetTravelerDetailByUserId function");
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

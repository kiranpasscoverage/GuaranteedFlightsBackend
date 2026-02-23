using Domain.FlightDb;
using Domain.Model;
using Microsoft.Extensions.Logging;
using Repository.Interface;

namespace Repository.Implementation
{
    public class TravelerFlightOrderMapperRepository : ITravelerFlightOrderMapperRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<TravelerFlightOrderMapperRepository> _logger;
        public TravelerFlightOrderMapperRepository(ILogger<TravelerFlightOrderMapperRepository> logger, FlightDbContext flightDbContext)
        {
            _logger = logger;
            _flightDbContext = flightDbContext;
        }
        public async Task<Guid> InsertTravelerMapperData(Guid? travelerId,Guid flightOrderId, Guid? userId)
        {
            try
            {
                TravelerFlightOrderMapper travelerMapperDataDTO = new TravelerFlightOrderMapper();
                travelerMapperDataDTO.TravelerId = travelerId;
                travelerMapperDataDTO.UserId =userId;
                travelerMapperDataDTO.FlightOrderId = flightOrderId;
                travelerMapperDataDTO.UpdatedAt = DateTime.Now;
                travelerMapperDataDTO.CreatedAt = DateTime.Now;
                travelerMapperDataDTO.Id = new Guid();

                _flightDbContext.TravelerFlightOrderMappers.Add(travelerMapperDataDTO);
                _flightDbContext.SaveChanges();

                return travelerMapperDataDTO.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the TravelerRepository while executing InsertTravelerMapperData function.");
                return Guid.Empty;
            }
        }

    }
}

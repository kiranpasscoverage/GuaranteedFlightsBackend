using amadeus.resources;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Repository.Interface;

namespace Repository.Implementation
{
    public class FlightOrdersRepository : IFlightOrdersRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<FlightOrdersRepository> _logger;
        public FlightOrdersRepository(ILogger<FlightOrdersRepository> logger, FlightDbContext flightDbContext)
        {
            _logger = logger;
            _flightDbContext = flightDbContext;
        }

        /// <summary>
        /// Insert order confirmation data in FlightOrders table.
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <returns></returns>
        public async Task<Guid> Insert(FlightOrderCreateQuery flightOrderedData)
        {
            try
            {
                FlightOrder flightOrder = new()
                {
                    AmadeusOrderId = flightOrderedData.id.IsNullOrEmpty() ? "" : flightOrderedData.id,
                    AmadeusQueuingOfficeId = flightOrderedData.queuingOfficeId.IsNullOrEmpty() ? "" : flightOrderedData.queuingOfficeId,
                    AmadeusReference = flightOrderedData.associatedRecords.FirstOrDefault().reference.IsNullOrEmpty() ? "" : flightOrderedData.associatedRecords.FirstOrDefault().reference,
                    Id = new Guid(),
                };

                await _flightDbContext.FlightOrders.AddAsync(flightOrder);
                await _flightDbContext.SaveChangesAsync();

                return flightOrder.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightOrdersRepository while executing InsertOrderData function.");

                return Guid.Empty;
            }
        }

    }
}

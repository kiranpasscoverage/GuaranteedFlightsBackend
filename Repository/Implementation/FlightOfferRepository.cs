using Domain.FlightDb;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Repository.Interface;

namespace Repository.Implementation
{
    public class FlightOfferRepository : IFlightOfferRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<FlightOfferRepository> _logger;

        public FlightOfferRepository(ILogger<FlightOfferRepository> logger, FlightDbContext flightDbContext)
        {
            _logger = logger;
            _flightDbContext = flightDbContext;
        }

        /// <summary>
        /// Insert record into the flight offer table.
        /// </summary>
        /// <param name="flightOffer"></param>
        /// <param name="flightOrderId"></param>
        /// <returns></returns>
        public async Task<Guid> Insert(amadeus.resources.FlightOffer flightOffer, Guid flightOrderId)
        {
            try
            {
                Domain.Model.FlightOffer flightOfferDb = new()
                {
                    NonHomogeneous = flightOffer.nonHomogeneous,
                    IncludedCheckedBagsOnly = flightOffer.pricingOptions.includedCheckedBagsOnly,
                    FareOption = flightOffer.travelerPricings.FirstOrDefault().fareOption.IsNullOrEmpty() ? "" : flightOffer.travelerPricings.FirstOrDefault().fareOption,
                    FareType = "PUBLISHED",
                    FlightOrderId = flightOrderId,
                    InstantTicketingRequired = flightOffer.instantTicketingRequired,
                    LastTicketingDate = flightOffer.lastTicketingDate.IsNullOrEmpty() ? DateTime.UtcNow : Convert.ToDateTime(flightOffer.lastTicketingDate),
                    NoPenaltyFare = flightOffer.pricingOptions.noPenaltyFare,
                    NoRestrictionFare = flightOffer.pricingOptions.noRestrictionFare,
                    OneWay = flightOffer.oneWay,
                    RefundableFare = flightOffer.pricingOptions.refundableFare,
                    Source = flightOffer.source,
                    TravelerType = flightOffer.travelerPricings.FirstOrDefault().travelerType.IsNullOrEmpty() ? "" : flightOffer.travelerPricings.FirstOrDefault().travelerType,

                    Id = new Guid(),
                };

                await _flightDbContext.FlightOffers.AddAsync(flightOfferDb);
                await _flightDbContext.SaveChangesAsync();

                return flightOfferDb.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightOfferRepository while executing Insert function.");

                return Guid.Empty;
            }
        }
    }
}

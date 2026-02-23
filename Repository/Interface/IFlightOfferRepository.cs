using amadeus.resources;

namespace Repository.Interface
{
    public interface IFlightOfferRepository
    {
        /// <summary>
        /// Insert record into the flight offer table.
        /// </summary>
        /// <param name="flightOffer"></param>
        /// <param name="flightOrderId"></param>
        /// <returns></returns>
        public Task<Guid> Insert(FlightOffer flightOffer, Guid flightOrderId);
    }
}

using amadeus.resources;

namespace Repository.Interface
{
    public interface IFlightOrdersRepository
    {
        /// <summary>
        /// Insert order confirmation data in FlightOrders table.
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <returns></returns>
        public Task<Guid> Insert(FlightOrderCreateQuery flightOrderedData);
    }
}

namespace Domain.DTO.FlightBooking
{
    /// <summary>
    /// Flight Offer Search Request DTO
    /// </summary>
    public class SearchCriteriaDTO
    {
        public int maxFlightOffers { get; set; }

        public string maxPrice { get; set; }    
        public FlightFiltersDTO flightFilters { get; set; }
    }
}

namespace Domain.DTO.FlightBooking
{
    /// <summary>
    /// Flight Offer Search Request DTO
    /// </summary>
    public class OriginDestinationDTO
    {
        public string id { get; set; }
        public string originLocationCode { get; set; }
        public string destinationLocationCode { get; set; }
        public DepartureDateTimeRangeDTO departureDateTimeRange { get; set; }
    }
}

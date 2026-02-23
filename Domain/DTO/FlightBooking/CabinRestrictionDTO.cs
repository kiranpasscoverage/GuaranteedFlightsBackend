namespace Domain.DTO.FlightBooking
{
    /// <summary>
    /// Flight Offer Search Request DTO
    /// </summary>
    public class CabinRestrictionDTO
    {
        public string cabin { get; set; }
        public string coverage { get; set; }
        public List<string> originDestinationIds { get; set; }
    }
}

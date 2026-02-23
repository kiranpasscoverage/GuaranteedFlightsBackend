namespace Domain.DTO.FlightBooking
{
    /// <summary>
    /// Flight Offer Search Request DTO
    /// </summary>
    public class TravelerDTO
    {
        public string id { get; set; }
        public string associatedAdultId { get; set; }
        public string travelerType { get; set; }
    }
}

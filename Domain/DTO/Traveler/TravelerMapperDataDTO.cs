namespace Domain.DTO.Traveler
{
    public class TravelerMapperDataDTO
    {
        public Guid Id { get; set; }
        public Guid? TravelerId { get; set; }
        public Guid FlightOrderId { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

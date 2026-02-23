using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store connect flight order and traveler details.
    /// </summary>
    public class TravelerFlightOrderMapper
    {
        public TravelerFlightOrderMapper()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]  
        public Guid Id { get; set; }
        public Guid? TravelerId { get; set; }
        public Guid FlightOrderId { get; set; }
        public Guid? UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

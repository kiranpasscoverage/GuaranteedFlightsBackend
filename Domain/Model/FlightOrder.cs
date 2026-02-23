using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store flight order details.
    /// </summary>
    public class FlightOrder
    {
        public FlightOrder()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string AmadeusOrderId { get; set; }
        public string AmadeusQueuingOfficeId { get; set; }
        public string AmadeusReference { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

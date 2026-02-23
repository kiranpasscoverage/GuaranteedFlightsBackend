using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store flight ticket fees details.
    /// </summary>
    public class Fee
    {
        public Fee()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public Guid PriceId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// This table will contain tax on final flight order pricing.
    /// </summary>
    public class Tax
    {
        public Tax()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Code { get; set; }
        public Guid PriceId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

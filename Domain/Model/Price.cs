using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store flight order price details.
    /// </summary>
    public class Price
    {
        public Price()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string Currency { get; set; }
        public decimal Total { get; set; }
        public decimal Base { get; set; }
        public decimal GrandTotal { get; set; }
        public string BillingCurrency { get; set; }
        public Guid FlightOfferId { get; set; }
        public decimal RefundableTaxes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

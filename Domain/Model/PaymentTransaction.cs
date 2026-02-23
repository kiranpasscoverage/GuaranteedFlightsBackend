using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store Payment Transaction details.
    /// </summary>
    public class PaymentTransaction
    {
        public PaymentTransaction()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string EventId { get; set; }
        public string PaymentIntentId { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountReceived { get; set; }
        public string ClientSecret { get; set; }
        public string Currency { get; set; }
        public string LatestChargeId { get; set; }
        public string PaymentMethodId { get; set; }
        public string Status { get; set; }
        public string IdempotencyKey { get; set; }
        public string? BookingStatus { get; set; }
        public Guid? FlightOrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

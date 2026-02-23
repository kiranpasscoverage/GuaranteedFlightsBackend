namespace Domain.DTO.Payement
{
    public class PaymentTransactionInputDTO
    {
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
        public Guid? FlightOrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

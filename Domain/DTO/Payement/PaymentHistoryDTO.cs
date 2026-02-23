namespace Domain.DTO.Payement
{
    public class PaymentHistoryDTO
    {
        public Guid PaymentId { get; set; } 
        public decimal AmountReceived { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public int NumberOfTheStops { get; set; }
        public string  ArrivalAirportCode {get;set;}
        public string DepartureAirportCode { get; set;} 
        public DateTime DepartureAirportTime { get; set; }
        public DateTime ArrivalAirportTime { get; set; }    
        public string AircraftCode { get; set; }
        public string Duration { get; set; }
        public string Cabin { get; set; }
        public string Farebasis { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? BookingStatus {get; set;}
        public string? FullName { get; set; }
        public string? PaymentIntentId { get; set; }
        public string? BookingId { get; set; }
    }
}

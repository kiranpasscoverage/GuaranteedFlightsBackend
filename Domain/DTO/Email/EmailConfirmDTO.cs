namespace Domain.DTO.Email
{
    public class EmailConfirmDTO
    {
        public string UserEmail { get; set; }
        public string TicketBookingID { get; set; }
        public string? SeatNumber { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public string SourcePortCode { get; set; }
        public string DestinationPortCode { get; set; }
        public string Terminal { get; set; }
        public string Class { get; set; }
        public string FlightCode { get; set; }
        public string BookingDate { get; set; }
        public string AirlineName { get; set; }
        public string ConfirmationCode { get; set; }
        public string BookedBy { get; set; }
        public string ContactNo { get; set; }
        public string FlightDuration { get; set; }
        public string TotalFair { get; set; }
    }
}

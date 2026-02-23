namespace Domain.DTO.Twilio
{
    public class TwilioSMSInputDTO
    {
        public string FlightNumber { get; set; }
        public string OriginCity { get; set; }
        public string DestinationCity { get; set; }
        public string TravelDate { get; set; }
        public string AirlineName { get; set; }
        public string contactNo { get; set; }
    }
}

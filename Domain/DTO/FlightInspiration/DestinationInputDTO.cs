namespace Domain.DTO.FlightInspiration
{
    public class DestinationInputDTO
    {
        public string? Origin { get; set; }

        public string? MaxPrice { get; set; }

        // The date format should be in the format "year-month" (e.g., 2017-03) and must be a date in the past.
       // public string Date { get; set; }                 
    }
}

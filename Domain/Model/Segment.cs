using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table containing the Itinerary segment details.
    /// </summary>
    public class Segment
    {
        public Segment()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public int NumberOfStops { get; set; }
        public bool BlacklistedInEU { get; set; }
        public string DepartureAirportCode { get; set; }
        public DateTime DepartureAirportTime { get; set; }
        public string ArrivalAirportCode { get; set; }
        public DateTime ArrivalAirportTime { get; set; }
        public string Number { get; set; }
        public string AircraftCode { get; set; }
        public string CarrierCode { get; set; }
        public string OperatingCarrierCode { get; set; }
        public string Duration { get; set; }

        #region Fare Details by Segment
        public string Cabin { get; set; }
        public string FareBasis { get; set; }
        #endregion

        public Guid FlightOfferId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

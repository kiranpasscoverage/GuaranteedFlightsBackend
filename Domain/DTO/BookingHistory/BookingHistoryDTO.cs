namespace Domain.DTO.BookingHistory
{
    /// <summary>
    /// Booking history dto for getting the values of user booking
    /// </summary>
    public class BookingHistoryDTO
    {
        public decimal Amount { get; set; }
        public Guid TransactionID { get; set; }

        public string? DepartureAirportCode { get; set; }
        public string? ArrivalAirportCode { get; set; }
        public string? DepartureAirportName { get; set; }
        public string? ArrivalAirportName { get; set; }

        public string? DepartureCity { get; set; }
        public string? ArrivalCity { get; set; }

        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }

        public string? CabinType { get; set; }

        // Primary user details
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string? FlightOrderId { get; set; }
        public string? AmadeusReference { get; set; }

        // New properties
        public string? LayoverInfo { get; set; }
        public int TotalSegments { get; set; }
        public bool HasLayovers { get; set; }

        // ✅ Associated travelers as objects, not a string
        public List<TravelerDTO> AssociatedTravelers { get; set; } = new();
    }

    public class TravelerDTO
    {
        public Guid TravelerId { get; set; }   // if you need DB Id
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

}

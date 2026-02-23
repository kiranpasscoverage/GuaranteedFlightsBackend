namespace Domain.DTO.BookingHistory
{

    public class BookingHistoryDetails
    {
        public string Cabin { get; set; }
        public string DepartureCode { get; set; }
        public string ArrivalCode { get; set; }
        public string OrderId { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal Amount { get; set; }
        public string BookingStatus { get; set; }
        public int TravelerCount { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public List<TravelerDetails> Travelers { get; set; }
    }

    public class TravelerDetails
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

}

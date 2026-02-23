namespace Domain.DTO.BookingHistory
{
    public class BookingStatusCount
    {
        public int Year { get; set; }
        public int Quarter { get; set; }
        public int Month { get; set; }
        public int YearlySuccessCount { get; set; }
        public int YearlyFailCount { get; set; }
        public int QuarterlySuccessCount { get; set; }
        public int QuarterlyFailCount { get; set; }
        public int MonthlySuccessCount { get; set; }
        public int MonthlyFailCount { get; set; }
    }
}

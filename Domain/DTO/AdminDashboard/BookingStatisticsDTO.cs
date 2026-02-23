namespace Domain.DTO.AdminDashboard
{
    public class BookingStatisticsDTO
    {

        public decimal CurrentPeriodBookings { get; set; }
        public decimal PreviousPeriodBookings { get; set; }
        public decimal  Percentage { get; set; }
        public int TotalBookings { get; set; }
        public string Outcome {  get; set; }    

    }
}

namespace Domain.DTO.Payement
{
    public class EarningsComparison
    {
        public decimal CurrentPeriodEarnings { get; set; }
        public decimal PreviousPeriodEarnings { get; set; }
        public decimal Percentage { get; set; }
        public decimal TotalEarnings { get; set; }
        public string Outcome { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store flight offer
    /// </summary>
    public class FlightOffer
    {
        public FlightOffer()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string? Source { get; set; }
        public bool InstantTicketingRequired { get; set; }
        public bool NonHomogeneous { get; set; }
        public bool OneWay { get; set; }
        public DateTime LastTicketingDate { get; set; }

        #region Pricing Option
        public bool IncludedCheckedBagsOnly { get; set; }
        public bool RefundableFare { get; set; }
        public bool NoRestrictionFare { get; set; }
        public bool NoPenaltyFare { get; set; }
        public string FareType { get; set; }
        #endregion

        public string FareOption { get; set; }
        public string TravelerType { get; set; }
        public Guid FlightOrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

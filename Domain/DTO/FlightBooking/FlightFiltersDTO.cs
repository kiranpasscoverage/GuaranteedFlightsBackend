namespace Domain.DTO.FlightBooking
{
    /// <summary>
    /// Flight Offer Search Request DTO
    /// </summary>
    public class FlightFiltersDTO
    {
        public List<CabinRestrictionDTO> cabinRestrictions { get; set; }
    }
}

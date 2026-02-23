namespace Domain.DTO.FlightBooking
{
    /// <summary>
    /// Flight Offer Search Request DTO
    /// </summary>
    public class FlightSearchRequestDto
    {
        public string currencyCode { get; set; }
        public List<OriginDestinationDTO> originDestinations { get; set; }
        public List<TravelerDTO> travelers { get; set; }
        public List<string> sources { get; set; }
        public SearchCriteriaDTO searchCriteria { get; set; }
    }
}

namespace Domain.DTO.SeatMapDTO
{
    public class SeatDTO
    {
        public string Cabin { get; set; }
        public string Number { get; set; }
        public CordinatesDto Cordinates { get; set; }
        public List<string> CharacteristicsCodes { get; set; }
        public List<SeatTravelerPricingDTO> TravelerPricing { get; set; }
    }
}

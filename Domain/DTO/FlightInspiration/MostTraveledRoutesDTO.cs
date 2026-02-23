namespace Domain.DTO.FlightInspiration
{
    public class MostTraveledRoutesDTO
    {
        public string OriginCityCode { get; set; }
        public string Period { get; set; }
        public int Max { get; set; } 
        public int Limit { get; set; } 
        public int Offset { get; set; } 
        public string Sort { get; set; } 

    }
}

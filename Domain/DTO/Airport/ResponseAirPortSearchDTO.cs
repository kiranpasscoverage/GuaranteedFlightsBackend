namespace Domain.DTO.Airport
{
    /// <summary>
    /// Search Airport response DTO
    /// </summary>
    public class ResponseAirPortSearchDTO
    {
        public string Type { get; set; }
        public string SubType { get; set; }
        public string Name { get; set; }
        public string DetailedName { get; set; }
        public string TimeZoneOffset { get; set; }
        public string IataCode { get; set; }
        public string CityName { get; set; }
        public string CityCode { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string RegionCode { get; set; }
    }
}

namespace Domain.DTO.SeatMap
{
    public class PriceDTO
    {
        public string currency { get; set; }
        public string total { get; set; }
        public string? Base { get; set; }
        public List<FeeDTO>? fees { get; set; }
        public string? grandTotal { get; set; }
    }
}

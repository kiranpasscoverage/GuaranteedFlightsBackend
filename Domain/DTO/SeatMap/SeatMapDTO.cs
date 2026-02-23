namespace Domain.DTO.SeatMapDTO
{
    public class SeatMapDTO
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public List<DeckDTO> Decks { get; set; }
    }
}

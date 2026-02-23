namespace Domain.DTO.SeatMapDTO
{
    public class DeckDTO
    {
        public int WidthOfSeat { get; set; }
        public int LengthOfSeat { get; set; }
        public int StrtSeatRow { get; set; }
        public int EndSeatRow { get; set; }
        public int StartOfWingsRow { get; set; }
        public int EndOfWingsRow { get; set; }

        public List<int> exitRowsSeats { get; set; }
        public List<SeatDTO> Seats { get; set; }
    }
}

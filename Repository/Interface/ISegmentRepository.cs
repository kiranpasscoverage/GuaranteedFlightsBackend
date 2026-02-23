using Domain.DTO.BookingHistory;

namespace Repository.Interface
{
    public interface ISegmentRepository
    {
        /// <summary>
        /// Insert record into the segment table.
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="flightOfferId"></param>
        /// <param name="fareBasis"></param>
        /// <returns></returns>
        Task<bool> Insert(amadeus.resources.Segment segment, Guid flightOfferId, string fareBasis);


        /// <summary>
        /// Getting the records from the booking
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<IEnumerable<BookingHistoryDTO>> GetFlightBookingDetailsByUserId(Guid userId);
    }
}

using Domain.DTO.BookingHistory;
using Domain.DTO.Response;

namespace Services.Interface
{
    public interface IBookingHistoryService
    {
        /// <summary>
        /// Get the bookingDetails history
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ResponseModel> GetBookingDetails(Guid userId);

        /// <summary>
        /// get booking details with payment status and booking status and also get the booking id from various traveler
        /// </summary>
        /// <param name="periodType"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
       Task<(List<BookingHistoryDetails> BookingDetails, int TotalRecords)> GetBookingReport(
       string periodType,
       DateTime? startDate,
       DateTime? endDate,
       int? pageNumber,
       int? pageSize,
       Guid? flightOfferId = null);

    }
}

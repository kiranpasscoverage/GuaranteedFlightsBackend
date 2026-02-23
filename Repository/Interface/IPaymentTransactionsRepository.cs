using Domain.DTO.AdminDashboard;
using Domain.DTO.BookingHistory;
using Domain.DTO.Payement;
using Domain.DTO.Response;

namespace Repository.Interface
{
    public interface IPaymentTransactionsRepository
    {
        /// <summary>
        /// Get payment details by payment intent from PaymentTransactions table
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        Task<string> Get(string paymentIntentId);

        /// <summary>
        /// Insert the record in the PaymentTransactions table.
        /// </summary>
        /// <param name="paymentTransactionJSON"></param>
        /// <returns></returns>
        Task<bool> Insert(string paymentTransactionJSON);

        /// <summary>
        /// Update the Flight Order Id where Payment Intent Id is matching.
        /// </summary>
        /// <param name="flightOrderId"></param>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        Task<bool> Update(Guid? flightOrderId, string paymentIntentId);

        /// <summary>
        /// Getting the details of the payment status with month
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        Task<BookingStatusCount> GetBookingStatusCounts(DateTime date);

        /// <summary>
        /// Update booking status
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <param name="bookingStatus"></param>
        /// <returns></returns>
        Task<bool> UpdateBookingStatus(string paymentIntentId, string bookingStatus);

        /// <summary>
        /// update payment Status 
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <param name="paymentStatus"></param>
        /// <returns></returns>
        Task<bool> UpdatePaymentStatus(string paymentIntentId, string paymentStatus);

        /// <summary>
        /// Queryable type method for
        /// getting data based on the passing 
        /// parameters
        /// </summary>
        /// <param name="paymentHistoryInputDTO"></param>
        /// <returns></returns>
        Task<PaginatedResponseDTO<PaymentHistoryDTO>> GetAllPaymentDetails(PaymentHistoryInputDTO paymentHistoryInputDTO);


        /// <summary>
        /// Get total earnings with respect to month, year and quarter. and also provide a comparison of sales with previous month, year and quarter.  
        /// </summary>
        /// <param name="periodType"></param>
        /// <returns></returns>
        Task<EarningsComparison> GetEarnings(string periodType);

        /// <summary>
        ///  Getting the booking counts 
        /// monthly quarterly and yearly 
        /// with response of total booking count till date and gain & 
        /// loss percentage with trend
        /// </summary>
        /// <param name="period"></param>
        /// <returns></returns>
        Task<BookingStatisticsDTO> GetBookingStatistics(string period);

     
        /// <summary>
        /// calculate refund with fare rule
        /// </summary>
        /// <param name="originalAmount"></param>
        /// <param name="arrivalDate"></param>
        /// <param name="cancellationDate"></param>
        /// <returns></returns>
        Task<decimal> CalculateRefund(decimal originalAmount, DateTime arrivalDate, DateTime cancellationDate);

        /// <summary>
        /// Get order placed date for order Id
        /// </summary>
        /// <param name="amadeusOrderId"></param>
        /// <returns></returns>
        Task<DateTime> GetCreatedAtByAmadeusOrderId(string amadeusOrderId);

        /// <summary>
        /// check payment intent is present
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        Task<string> checkpayementintentid(string paymentIntentId);
    }
}



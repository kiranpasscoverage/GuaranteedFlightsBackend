using Domain.DTO.BookingHistory;
using Domain.DTO.Response;
using Domain.Enum;
using Domain.FlightDb;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Services.Interface;

namespace Services.Implementation
{
    public class BookingHistoryService : IBookingHistoryService
    {
        private readonly ISegmentRepository _segmentRepository;
        private readonly ILogger<BookingHistoryService> _logger;
        private readonly FlightDbContext _flightDbContext;
        public BookingHistoryService(ISegmentRepository segmentRepository, ILogger<BookingHistoryService> logger, FlightDbContext flightDbContext)
        {
            _segmentRepository = segmentRepository;
            _logger = logger;
            _flightDbContext = flightDbContext;
        }

        /// <summary>
        /// Getting the booking details
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetBookingDetails(Guid userId)
        {
            try
            {
                var result = await _segmentRepository.GetFlightBookingDetailsByUserId(userId);

                if (result != null)
                {
                    return new ResponseModel
                    {
                        Data = result,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "Successfully get the bookingDetails"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "Operation failed due to wrong userId"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the BookingHistoryService while executing the GetBookingDetails function.");

                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error"
                };
            }
        }

        /// <summary>
        /// get booking details with payment status and booking status and also get the booking id from various traveler
        /// </summary>
        /// <param name="periodType"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<(List<BookingHistoryDetails> BookingDetails, int TotalRecords)> GetBookingReport(
        string periodType,
        DateTime? startDate,
        DateTime? endDate,
        int? pageNumber,
        int? pageSize,
        Guid? flightOfferId = null) // Add flightOfferId as a parameter
        {
            try
            {
                DateTime currentDate = DateTime.UtcNow;
                DateTime periodStartDate, periodEndDate;

                // Determine the date range based on the periodType and optional dates
                switch (periodType.ToLower())
                {
                    case "month":
                        periodStartDate = startDate ?? new DateTime(currentDate.Year, currentDate.Month, 1);
                        periodEndDate = endDate ?? currentDate;
                        break;
                    case "quarter":
                        int currentQuarter = (currentDate.Month - 1) / 3 + 1;
                        periodStartDate = startDate ?? new DateTime(currentDate.Year, (currentQuarter - 1) * 3 + 1, 1);
                        periodEndDate = endDate ?? currentDate;
                        break;
                    case "year":
                        periodStartDate = startDate ?? new DateTime(currentDate.Year, 1, 1);
                        periodEndDate = endDate ?? currentDate;
                        break;
                    default:
                        _logger.LogError("Invalid input. Please specify 'month', 'quarter', or 'year'.");
                        return (null, 0);
                }

                // Filter payment transactions based on the date range and booking status
                var paymentTransactionsQuery = _flightDbContext.PaymentTransactions
                    .Where(pt => pt.FlightOrderId != null &&
                                 (pt.CreatedAt >= periodStartDate && pt.CreatedAt <= periodEndDate) &&
                                 (pt.BookingStatus == "Success" || pt.BookingStatus == "Failed"))
                    .AsNoTracking();

                // Apply filtering by FlightOfferId if provided
                if (flightOfferId.HasValue)
                {
                    paymentTransactionsQuery = paymentTransactionsQuery
                        .Where(pt => pt.FlightOrderId == flightOfferId.Value);
                }

                IQueryable<BookingHistoryDetails> paginatedBookingDetailsQuery = from payment in paymentTransactionsQuery
                                                                                 join flightOrder in _flightDbContext.FlightOrders.AsNoTracking()
                                                                                 on payment.FlightOrderId equals flightOrder.Id
                                                                                 join flightOffer in _flightDbContext.FlightOffers.AsNoTracking()
                                                                                 on flightOrder.Id equals flightOffer.FlightOrderId
                                                                                 join segment in _flightDbContext.Segments.AsNoTracking()
                                                                                 on flightOffer.Id equals segment.FlightOfferId
                                                                                 join mapper in _flightDbContext.TravelerFlightOrderMappers.AsNoTracking()
                                                                                 on flightOrder.Id equals mapper.FlightOrderId into travelers
                                                                                 from t in travelers.DefaultIfEmpty()
                                                                                 join user in _flightDbContext.Users.AsNoTracking()
                                                                                 on t.UserId equals user.Id into users
                                                                                 from u in users.DefaultIfEmpty()
                                                                                 select new BookingHistoryDetails
                                                                                 {
                                                                                     Cabin = segment.Cabin,
                                                                                     DepartureCode = segment.DepartureAirportCode,
                                                                                     ArrivalCode = segment.ArrivalAirportCode,
                                                                                     OrderId = flightOrder.AmadeusOrderId,
                                                                                     BookingDate = flightOffer.CreatedAt,
                                                                                     Amount = payment.Amount,
                                                                                     BookingStatus = payment.BookingStatus,
                                                                                     UserFirstName = u.FirstName,
                                                                                     UserLastName = u.LastName
                                                                                 };

                // Get total record count
                var totalRecords = await paginatedBookingDetailsQuery.CountAsync();

                // Apply pagination if pageNumber and pageSize are provided
                if (pageNumber > 0 && pageSize > 0)
                {
                    paginatedBookingDetailsQuery = paginatedBookingDetailsQuery
                        .Skip((pageNumber.Value - 1) * pageSize.Value)
                        .Take(pageSize.Value);
                }

                // Fetch the paginated booking details
                var paginatedBookingDetails = await paginatedBookingDetailsQuery.ToListAsync();

                return (paginatedBookingDetails, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the BookingHistoryService while executing the GetBookingReport function.");
                return (null, 0);
            }
        }

    }

}

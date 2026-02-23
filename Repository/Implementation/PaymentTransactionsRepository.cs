using amadeus;
using Domain.DTO.AdminDashboard;
using Domain.DTO.BookingHistory;
using Domain.DTO.Payement;
using Domain.DTO.Response;
using Domain.DTO.Stripe;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace Repository.Interface
{
    public class PaymentTransactionsRepository : IPaymentTransactionsRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<PaymentTransactionsRepository> _logger;

        public PaymentTransactionsRepository(FlightDbContext flightDbContext, ILogger<PaymentTransactionsRepository> logger)
        {
            _flightDbContext = flightDbContext;
            _logger = logger;
        }

        /// <summary>
        /// Get payment details by payment intent from PaymentTransactions table
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        public async Task<string> Get(string paymentIntentId)
        {
            return _flightDbContext.PaymentTransactions.Where(x => x.PaymentIntentId == paymentIntentId).Select(x => x.Status.ToString()).FirstOrDefault();
        }

        /// <summary>
        /// Insert the record in the PaymentTransactions table.
        /// </summary>
        /// <param name="paymentTransactionJSON"></param>
        /// <returns></returns>
        public async Task<bool> Insert(string paymentTransactionJSON)
        {
            try
            {
                PaymentIntentJsonParseDTO paymentIntentJsonParse = JsonSerializer.Deserialize<PaymentIntentJsonParseDTO>(paymentTransactionJSON);

                PaymentTransaction paymentTransaction = new()
                {
                    EventId = paymentIntentJsonParse.id,
                    PaymentIntentId = paymentIntentJsonParse.data.@object.id,
                    Amount = Convert.ToDecimal(paymentIntentJsonParse.data.@object.amount) / 100,
                    AmountReceived = Convert.ToDecimal(paymentIntentJsonParse.data.@object.amount_received) / 100,
                    ClientSecret = paymentIntentJsonParse.data.@object.client_secret,
                    Currency = paymentIntentJsonParse.data.@object.currency.ToUpper(),
                    LatestChargeId = paymentIntentJsonParse.data.@object.latest_charge,
                    PaymentMethodId = paymentIntentJsonParse.data.@object.payment_method,
                    Status = paymentIntentJsonParse.data.@object.status,
                    IdempotencyKey = paymentIntentJsonParse.request.idempotency_key,
                };

                _flightDbContext.PaymentTransactions.Add(paymentTransaction);
                _flightDbContext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentTransactionsRepository while executing Insert function.");

                return false;
            }
        }

        /// <summary>
        /// Update the Flight Order Id where Payment Intent Id is matching.
        /// </summary>
        /// <param name="flightOrderId"></param>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        public async Task<bool> Update(Guid? flightOrderId, string paymentIntentId)
        {
            try
            {
                if (paymentIntentId.IsNullOrEmpty())
                {
                    _logger.LogError("There is an error encountered in the PaymentTransactionsRepository while executing Update function. Payment Intent Id is either null or empty.", paymentIntentId);

                    return false;
                }

                if (flightOrderId == Guid.Empty)
                {
                    _logger.LogError("There is an error encountered in the PaymentTransactionsRepository while executing Update function. Flight Order Id is either null or empty.", flightOrderId);

                    return false;
                }

                PaymentTransaction paymentTransaction = _flightDbContext.PaymentTransactions.Where(x => x.PaymentIntentId == paymentIntentId).FirstOrDefault();

                if (paymentTransaction != null)
                {
                    paymentTransaction.FlightOrderId = flightOrderId;

                    _flightDbContext.PaymentTransactions.Update(paymentTransaction);
                    await _flightDbContext.SaveChangesAsync();

                    return true;
                }
                else
                {
                    _logger.LogError("There is an error encountered in the PaymentTransactionsRepository while executing Update function. No Payment Transaction found with the given Payment Intent Id", paymentIntentId);

                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentTransactionsRepository while executing Update function.");

                return false;
            }
        }

        /// <summary>
        /// Getting the details of the payment status with month
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<BookingStatusCount> GetBookingStatusCounts(DateTime date)
        {
            try
            {
                int year = date.Year;
                int month = date.Month;
                int quarter = (month - 1) / 3 + 1;
                int startMonth = (quarter - 1) * 3 + 1;
                int endMonth = startMonth + 2;

                var yearlyBookings = await _flightDbContext.PaymentTransactions
                     .Where(mb => mb.CreatedAt.Year == year)
                     .ToListAsync();
                var quarterlyBookings = await _flightDbContext.PaymentTransactions
                     .Where(mb => mb.CreatedAt.Year == year && mb.CreatedAt.Month >= startMonth && mb.CreatedAt.Month <= endMonth)
                     .ToListAsync();
                var monthlyBookings = await _flightDbContext.PaymentTransactions
                     .Where(mb => mb.CreatedAt.Year == year && mb.CreatedAt.Month == month)
                     .ToListAsync();
                var yearlySuccessCount = yearlyBookings.Count(b => b.BookingStatus == "Success");
                var yearlyFailCount = yearlyBookings.Count(b => b.BookingStatus == "Failed");

                var quarterlySuccessCount = quarterlyBookings.Count(b => b.BookingStatus == "Success");
                var quarterlyFailCount = quarterlyBookings.Count(b => b.BookingStatus == "Failed");

                var monthlySuccessCount = monthlyBookings.Count(b => b.BookingStatus == "Success");
                var monthlyFailCount = monthlyBookings.Count(b => b.BookingStatus == "Failed");
                
                return new BookingStatusCount
                {
                    Year = year,
                    Quarter = quarter,
                    Month = month,
                    YearlySuccessCount = yearlySuccessCount,
                    YearlyFailCount = yearlyFailCount,
                    QuarterlySuccessCount = quarterlySuccessCount,
                    QuarterlyFailCount = quarterlyFailCount,
                    MonthlySuccessCount = monthlySuccessCount,
                    MonthlyFailCount = monthlyFailCount
                };

            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the PaymentTransactionsRepository while executing GetBookingStatusCounts function.", ex);
                return new BookingStatusCount();
            }
        }

     
        /// <summary>
        /// Update booking status
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <param name="bookingStatus"></param>
        /// <returns></returns>
        public async Task<bool> UpdateBookingStatus(string paymentIntentId, string bookingStatus)
        {
            try
            {
                if (paymentIntentId.IsNullOrEmpty())
                {
                    _logger.LogError("There is an error encountered in the UpdateBookingStatus while executing Update function. Payment Intent Id is either null or empty.", paymentIntentId);

                    return false;
                }

                if (bookingStatus == null)
                {
                    _logger.LogError("There is an error encountered in the UpdateBookingStatus while executing Update function. bookingStatus is either null or empty.", bookingStatus);

                    return false;
                }

                PaymentTransaction paymentTransaction = _flightDbContext.PaymentTransactions.Where(x => x.PaymentIntentId == paymentIntentId).FirstOrDefault();

                if (paymentTransaction != null)
                {
                    paymentTransaction.BookingStatus = bookingStatus;

                    _flightDbContext.PaymentTransactions.Update(paymentTransaction);
                    _flightDbContext.SaveChanges();

                    return true;
                }
                else
                {
                    _logger.LogError("There is an error encountered in the PaymentTransactionsRepository while executingUpdateBookingStatus function. No Payment Transaction found with the given Payment Intent Id", paymentIntentId);

                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentTransactionsRepository while executing Update function.");

                return false;
            }
        }


        /// <summary>
        /// update payment Status 
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <param name="paymentStatus"></param>
        /// <returns></returns>
        public async Task<bool> UpdatePaymentStatus(string paymentIntentId, string paymentStatus)
        {
            try
            {
                if (paymentIntentId.IsNullOrEmpty())
                {
                    _logger.LogError("There is an error encountered in the UpdateBookingStatus while executing Update function. Payment Intent Id is either null or empty.", paymentIntentId);

                    return false;
                }

                if (paymentStatus == null)
                {
                    _logger.LogError("There is an error encountered in the UpdateBookingStatus while executing Update function. UpdatePaymentStatus is either null or empty.", paymentStatus);

                    return false;
                }

                PaymentTransaction paymentTransaction = _flightDbContext.PaymentTransactions.Where(x => x.PaymentIntentId == paymentIntentId).FirstOrDefault();

                if (paymentTransaction != null)
                {
                    paymentTransaction.Status = paymentStatus;

                    _flightDbContext.PaymentTransactions.Update(paymentTransaction);
                    _flightDbContext.SaveChanges();

                    return true;
                }
                else
                {
                    _logger.LogError("There is an error encountered in the PaymentTransactionsRepository while executing updatepaymentStatus function. No Payment Transaction found with the given Payment Intent Id", paymentIntentId);

                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentTransactionsRepository while executing UpdatepaymentStatus function.");

                return false;
            }
        }

        /// <summary>
        ///  Queryable type method for
        /// getting data based on the passing 
        /// </summary>
        /// <param name="paymentHistoryInputDTO"></param>
        /// <returns></returns>
        public async Task<PaginatedResponseDTO<PaymentHistoryDTO>> GetAllPaymentDetails(PaymentHistoryInputDTO paymentHistoryInputDTO)
        {
            try
            {
                // Start with base query for successful payments
                var baseQuery = _flightDbContext.PaymentTransactions
                    .Where(pt => pt.BookingStatus == "Success");

                // Apply filters
                if (!string.IsNullOrEmpty(paymentHistoryInputDTO.firstName))
                {
                    baseQuery = baseQuery.Where(pt => pt.PaymentIntentId == paymentHistoryInputDTO.firstName);
                }
                else if (paymentHistoryInputDTO.startDate.HasValue && paymentHistoryInputDTO.endDate.HasValue)
                {
                    baseQuery = baseQuery.Where(pt =>
                        pt.CreatedAt >= paymentHistoryInputDTO.startDate.Value &&
                        pt.CreatedAt <= paymentHistoryInputDTO.endDate.Value);
                }

                // Get total count for pagination
                var totalCount = await baseQuery.CountAsync();

                // Get paginated payment transactions
                var paymentTransactions = await baseQuery
                    .OrderByDescending(pt => pt.CreatedAt)
                    .Skip((paymentHistoryInputDTO.pageNumber - 1) * paymentHistoryInputDTO.pageSize)
                    .Take(paymentHistoryInputDTO.pageSize)
                    .ToListAsync();

                // Get user information for the payment transactions
                var flightOrderIds = paymentTransactions.Select(pt => pt.FlightOrderId).Where(id => id.HasValue).Select(id => id.Value).ToList();
                
                var userMappers = await _flightDbContext.TravelerFlightOrderMappers
                    .Where(tfm => flightOrderIds.Contains(tfm.FlightOrderId))
                    .ToListAsync();

                var userIds = userMappers.Select(um => um.UserId).ToList();
                
                var users = await _flightDbContext.Users
                    .Where(u => userIds.Contains(u.Id))
                    .ToListAsync();

                // Create lookup dictionaries for efficient data retrieval
                var userMapperLookup = userMappers.ToLookup(um => um.FlightOrderId);
                var userLookup = users.ToLookup(u => u.Id);

                // Build the result
                var paginatedResult = paymentTransactions.Select(pt =>
                {
                    var userMapper = pt.FlightOrderId.HasValue ? userMapperLookup[pt.FlightOrderId.Value].FirstOrDefault() : null;
                    var user = userMapper != null && userMapper.UserId.HasValue ? userLookup[userMapper.UserId.Value].FirstOrDefault() : null;
                    
                    string fullName = "N/A";
                    if (user != null)
                    {
                        fullName = $"{user.FirstName} {user.LastName}".Trim();
                        if (string.IsNullOrEmpty(fullName))
                        {
                            fullName = "N/A";
                        }
                    }

                    return new PaymentHistoryDTO
                    {
                        PaymentId = pt.Id,
                        AmountReceived = pt.AmountReceived,
                        Currency = pt.Currency,
                        Status = pt.Status,
                        BookingStatus = pt.BookingStatus,
                        CreatedAt = pt.CreatedAt,
                        FullName = fullName,
                        PaymentIntentId = pt.PaymentIntentId
                    };
                }).ToList();

                return new PaginatedResponseDTO<PaymentHistoryDTO>
                {
                    Data = paginatedResult,
                    PageNumber = paymentHistoryInputDTO.pageNumber,
                    PageSize = paymentHistoryInputDTO.pageSize,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PaymentTransactionsRepository.GetAllPaymentDetails");

                return new PaginatedResponseDTO<PaymentHistoryDTO>
                {
                    Data = null,
                    PageNumber = 0,
                    PageSize = 0,
                    TotalCount = 0
                };
            }
        }





        /// <summary>
        /// Get total earnings with respect to month, year and quarter. and also provide a comparison of sales with privious month, year and quarter.  
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<EarningsComparison> GetEarnings(string periodType)
        {
            try
            {
                DateTime currentDate = DateTime.Now;
                int currentYear = currentDate.Year;
                int currentMonth = currentDate.Month;
                int currentQuarter = (currentMonth - 1) / 3 + 1;

                List<PaymentTransaction> currentPeriodBookings;
                List<PaymentTransaction> previousPeriodBookings;

                if (periodType.ToLower() == "month")
                {
                    // Current month bookings
                    currentPeriodBookings = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == currentYear && mb.CreatedAt.Month == currentMonth && mb.BookingStatus == "Success")
                        .ToListAsync();

                    // Previous month bookings
                    DateTime previousMonthDate = currentDate.AddMonths(-1);
                    int previousYear = previousMonthDate.Year;
                    int previousMonth = previousMonthDate.Month;

                    previousPeriodBookings = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == previousYear && mb.CreatedAt.Month == previousMonth && mb.BookingStatus == "Success")
                        .ToListAsync();
                }
                else if (periodType.ToLower() == "quarter")
                {
                    // Current quarter bookings
                    int startMonthCurrentQuarter = (currentQuarter - 1) * 3 + 1;
                    int endMonthCurrentQuarter = startMonthCurrentQuarter + 2;

                    currentPeriodBookings = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == currentYear && mb.CreatedAt.Month >= startMonthCurrentQuarter && mb.CreatedAt.Month <= endMonthCurrentQuarter && mb.BookingStatus == "Success")
                        .ToListAsync();

                    // Previous quarter bookings
                    DateTime previousQuarterDate = currentDate.AddMonths(-3);
                    int previousQuarter = ((previousQuarterDate.Month - 1) / 3) + 1;
                    int startMonthPreviousQuarter = (previousQuarter - 1) * 3 + 1;
                    int endMonthPreviousQuarter = startMonthPreviousQuarter + 2;
                    int previousQuarterYear = previousQuarterDate.Year;

                    previousPeriodBookings = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == previousQuarterYear && mb.CreatedAt.Month >= startMonthPreviousQuarter && mb.CreatedAt.Month <= endMonthPreviousQuarter && mb.BookingStatus == "Success")
                        .ToListAsync();
                }
                else if (periodType.ToLower() == "year")
                {
                    // Current year bookings
                    currentPeriodBookings = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == currentYear && mb.BookingStatus == "Success")
                        .ToListAsync();

                    // Previous year bookings
                    int previousYear = currentYear - 1;

                    previousPeriodBookings = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == previousYear && mb.BookingStatus == "Success")
                        .ToListAsync();
                }
                else
                {
                    _logger.LogError("Invalid input. Please specify 'month', 'quarter', or 'year'.");

                    return null;
                }
                // Calculate total earnings till date for the current year
                var totalEarningsTillDate = await _flightDbContext.PaymentTransactions
                    .Where(mb => mb.CreatedAt.Year == currentYear && mb.CreatedAt <= currentDate && mb.BookingStatus == "Success")
                    .SumAsync(b => b.Amount);

                decimal currentPeriodEarnings = currentPeriodBookings.Sum(b => b.Amount);
                decimal previousPeriodEarnings = previousPeriodBookings.Sum(b => b.Amount);

                decimal percentageChange = previousPeriodEarnings == 0 ? 100 : ((currentPeriodEarnings - previousPeriodEarnings) / previousPeriodEarnings) * 100;
                string profitOrLossIndicator = currentPeriodEarnings >= previousPeriodEarnings ? "Profit" : "Loss";
                return new EarningsComparison
                {
                    CurrentPeriodEarnings = currentPeriodEarnings,
                    PreviousPeriodEarnings = previousPeriodEarnings,
                    Percentage = percentageChange,
                    TotalEarnings = totalEarningsTillDate,
                    Outcome = profitOrLossIndicator
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentTransactionsRepository while executing GetEarnings function.");
                return null;
            }
        }

        /// <summary>
        /// Getting the booking counts 
        /// monthly quarterly and yearly 
        /// with response of total booking count till date and gain & 
        /// loss percentage with outcome
        /// </summary>
        /// <param name="period"></param>
        /// <returns></returns>
        public async Task<BookingStatisticsDTO> GetBookingStatistics(string periodType)
        {
            try
            {
                DateTime currentDate = DateTime.Now;
                int currentYear = currentDate.Year;
                int currentMonth = currentDate.Month;
                int currentQuarter = (currentMonth - 1) / 3 + 1;

                List<PaymentTransaction> currentPeriodBooking;
                List<PaymentTransaction> previousPeriodBooking;

                if (periodType.ToLower() == "month")
                {
                    // Current month bookings
                    currentPeriodBooking = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == currentYear && mb.CreatedAt.Month == currentMonth && mb.BookingStatus == "Success")
                        .ToListAsync();

                    // Previous month bookings
                    DateTime previousMonthDate = currentDate.AddMonths(-1);
                    int previousYear = previousMonthDate.Year;
                    int previousMonth = previousMonthDate.Month;

                    previousPeriodBooking = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == previousYear && mb.CreatedAt.Month == previousMonth && mb.BookingStatus == "Success")
                        .ToListAsync();
                }
                else if (periodType.ToLower() == "quarter")
                {
                    // Current quarter bookings
                    int startMonthCurrentQuarter = (currentQuarter - 1) * 3 + 1;
                    int endMonthCurrentQuarter = startMonthCurrentQuarter + 2;

                    currentPeriodBooking = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == currentYear && mb.CreatedAt.Month >= startMonthCurrentQuarter && 
                        mb.CreatedAt.Month <= endMonthCurrentQuarter && mb.BookingStatus == "Success")
                        .ToListAsync();

                    // Previous quarter bookings
                    DateTime previousQuarterDate = currentDate.AddMonths(-3);
                    int previousQuarter = ((previousQuarterDate.Month - 1) / 3) + 1;
                    int startMonthPreviousQuarter = (previousQuarter - 1) * 3 + 1;
                    int endMonthPreviousQuarter = startMonthPreviousQuarter + 2;
                    int previousQuarterYear = previousQuarterDate.Year;

                    previousPeriodBooking = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == previousQuarterYear && mb.CreatedAt.Month >= startMonthPreviousQuarter && mb.CreatedAt.Month <= endMonthPreviousQuarter && mb.BookingStatus == "Success")
                        .ToListAsync();
                }
                else if (periodType.ToLower() == "year")
                {
                    // Current year bookings
                    currentPeriodBooking = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == currentYear && mb.BookingStatus == "Success")
                        .ToListAsync();

                    // Previous year bookings
                    int previousYear = currentYear - 1;

                    previousPeriodBooking = await _flightDbContext.PaymentTransactions
                        .Where(mb => mb.CreatedAt.Year == previousYear && mb.BookingStatus == "Success")
                        .ToListAsync();
                }
                else
                {
                    _logger.LogError("Invalid input. Please specify 'month', 'quarter', or 'year'.");

                    return null;
                }
                // Calculate total earnings till date for the current year
                var totalBookingsTillDate = await _flightDbContext.PaymentTransactions
                    .Where(mb => mb.CreatedAt.Year == currentYear && mb.CreatedAt <= currentDate && mb.BookingStatus == "Success")
                    .CountAsync();

                decimal currentPeriodBookings = currentPeriodBooking.Count();
                decimal previousPeriodBookings = previousPeriodBooking.Count();
                
                decimal percentageChange = previousPeriodBookings == 0 ? 100 : ((currentPeriodBookings - previousPeriodBookings) / previousPeriodBookings) * 100;
                string profitOrLossIndicator = currentPeriodBookings >= previousPeriodBookings ? "Profit" : "Loss";
                return new BookingStatisticsDTO
                {
                    CurrentPeriodBookings= currentPeriodBookings,
                    PreviousPeriodBookings = previousPeriodBookings,
                    Percentage = percentageChange,
                    TotalBookings = totalBookingsTillDate ,
                    Outcome = profitOrLossIndicator

                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentTransactionsRepository while executing GetBookingStatistics function.");
                return null;
            }
        }

        /// <summary>
        /// Get order placed date for order Id
        /// </summary>
        /// <param name="amadeusOrderId"></param>
        /// <returns></returns>
        public async Task<DateTime> GetCreatedAtByAmadeusOrderId(string amadeusOrderId)
        {
            try
            {

                var createdAt = await _flightDbContext.FlightOrders
                    .Where(fo => fo.AmadeusOrderId == amadeusOrderId)
                    .Select(fo => fo.CreatedAt)
                    .FirstOrDefaultAsync();

                if (createdAt == null)
                {
                    _logger.LogWarning($"No CreatedAt date found for AmadeusOrderId: {amadeusOrderId}. Returning default value.");
                    return DateTime.MinValue;
                }

                return createdAt;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error encountered while retrieving CreatedAt date for AmadeusOrderId.");
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// calculate refund with fare rule
        /// </summary>
        /// <param name="originalAmount"></param>
        /// <param name="arrivalDate"></param>
        /// <param name="cancellationDate"></param>
        /// <returns></returns>
        public async Task<decimal> CalculateRefund(decimal originalAmount, DateTime arrivalDate, DateTime cancellationDate)
        {

            decimal refundAmount = CalculateRefundAmount(originalAmount, arrivalDate, cancellationDate);

            return await Task.FromResult(refundAmount);
        }

        /// <summary>
        /// calulate refund amount through original amount 
        /// </summary>
        /// <param name="originalAmount"></param>
        /// <param name="arrivalDate"></param>
        /// <param name="cancellationDate"></param>
        /// <returns></returns>
        public decimal CalculateRefundAmount(decimal originalAmount, DateTime arrivalDate, DateTime cancellationDate)
        {
            var weeksBeforeCancellation = (arrivalDate - cancellationDate).TotalDays / 7;
            decimal deductionPercentage = 0;

            // Deduction logic based on cancellation time
            if (weeksBeforeCancellation >= 8)
            {
                deductionPercentage = 0m;
            }
            else if (weeksBeforeCancellation >= 4 && weeksBeforeCancellation < 8)
            {
                deductionPercentage = 0.30m;
            }
            else if (weeksBeforeCancellation >= 2 && weeksBeforeCancellation < 4)
            {
                deductionPercentage = 0.50m;
            }
            else
            {
                deductionPercentage = 1.00m;
            }

            return originalAmount - (originalAmount * deductionPercentage);
        }
        
        /// <summary>
        /// check payment intent is present
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        public async Task<string> checkpayementintentid(string paymentIntentId)
        {
            return _flightDbContext.PaymentTransactions.Where(x => x.PaymentIntentId == paymentIntentId).Select(x => x.PaymentIntentId.ToString()).FirstOrDefault();
        }
    }
}
    



using Domain.DTO.Payement;
using Domain.DTO.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Services.Interface;

namespace Services.Implementation
{
    public class AdminPaymentHistoryService:IAdminPaymentHistoryService
    {
        private readonly IPaymentTransactionsRepository _paymentTransactionsRepository;
        private readonly ILogger<AdminPaymentHistoryService> _logger;
        public AdminPaymentHistoryService(IPaymentTransactionsRepository paymentTransactionsRepository, ILogger<AdminPaymentHistoryService> logger)
        {
            _paymentTransactionsRepository = paymentTransactionsRepository;
            _logger = logger;
        }

        /// <summary>
        /// Getting all relevant details of payments done in the past in 
        /// the paginated response 
        /// </summary>
        /// <param name="paymentHistoryInputDTO"></param>
        /// <returns></returns>
        public async Task<PaginatedResponseDTO<PaymentHistoryDTO>> GetPaymentHistoryDetails(PaymentHistoryInputDTO paymentHistoryInputDTO)
        {
            try
            {
                return await _paymentTransactionsRepository.GetAllPaymentDetails(paymentHistoryInputDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in AdminDashboardService while executing GetPaymentHistoryDetails.");

                return new PaginatedResponseDTO<PaymentHistoryDTO>
                {
                    Data = null,
                    PageNumber = 0,
                    PageSize = 0,
                    TotalCount = 0
                };
            }
        }


    }
}

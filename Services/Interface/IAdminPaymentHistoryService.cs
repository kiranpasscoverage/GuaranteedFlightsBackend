using Domain.DTO.Payement;
using Domain.DTO.Response;

namespace Services.Interface
{
    public interface IAdminPaymentHistoryService
    {
        /// <summary>
        /// Getting the payments history 
        /// in the paginated response
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<PaginatedResponseDTO<PaymentHistoryDTO>> GetPaymentHistoryDetails(PaymentHistoryInputDTO paymentHistoryInputDTO);
    }
}

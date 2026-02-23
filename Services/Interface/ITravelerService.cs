using Domain.DTO.Response;

namespace Services.Interface
{
    public interface ITravelerService
    {
        /// <summary>
        /// Getting the other travelers details by primary traveler userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ResponseModel> GetTravelerDetailByUserId(Guid userId);
    }
}

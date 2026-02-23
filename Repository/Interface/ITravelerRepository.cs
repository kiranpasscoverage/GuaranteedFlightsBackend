using amadeus.resources;
using Domain.DTO.Traveler;
using Domain.DTO.Travelers;

namespace Repository.Interface
{
    public interface ITravelerRepository
    {
        /// <summary>
        /// get traveler detail by assosiated id
        /// </summary>
        /// <param name="associatedId"></param>
        /// <returns></returns>
       Task<List<TravelerDTO>> GetTravelerByassociatedId(Guid? associatedId);

        /// <summary>
        /// Insert traveler data
        /// </summary>
        /// <param name="traveler"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
       Task<Guid> InsertTravelerData(TravelerElement traveler, Guid? userId);

        /// <summary>
        ///  Getting associated travelers by primary traveler userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<IEnumerable<TravelersDTO>> GetTravelersByUserId(Guid userId);
    }
        
}

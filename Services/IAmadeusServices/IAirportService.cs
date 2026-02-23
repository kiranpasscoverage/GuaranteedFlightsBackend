using Domain.DTO.Airport;
using Domain.DTO.Response;

namespace Services.IAmadeusServices
{
    public interface IAirportService
    {
        /// <summary>
        ///  API for getting nearest airport using location code
        /// </summary>
        /// <param name="loactionCodeInputDTO"></param>
        /// <returns></returns>
         Task<ResponseModel> NearestAirport(LoactionCodeInputDTO loactionCodeInputDTO);

        /// <summary>
        /// Returns a list of airports and cities matching a given keyword.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Task<ResponseModel> AirportSearch(string query);
    }
}

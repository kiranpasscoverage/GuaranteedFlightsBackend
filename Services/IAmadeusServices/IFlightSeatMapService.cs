using Domain.DTO.Response;

namespace Services.IAmadeusServices
{
    public interface IFlightSeatMapService
    {
        /// <summary>
        /// API to get seat deatails
        /// </summary>
        /// <param name="flightSeatMapsDTO"></param>
        /// <returns></returns>
        Task<ResponseModel> FlightSeatMaps(dynamic flightSeatMapsDTO);
    }
}

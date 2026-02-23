using Domain.DTO.FlightInspiration;
using Domain.DTO.Response;


namespace Services.IAmadeusServices
{
    public interface IFlightInspirationService
    {
        /// <summary>
        /// Get TOP USA locations.
        /// </summary>
        /// <param name="topDestinationRq"></param>
        /// <returns></returns>
        Task<ResponseModel> GetTopUSALocation(DestinationInputDTO topDestinationRq);

        /// <summary>
        /// Most booked destination of USA
        /// </summary>
        /// <param name="topDestinationRq"></param>
        /// <returns></returns>
        Task<ResponseModel> MostBookedDestination(DestinationInputDTO topDestinationRq);
 
    }
}

using amadeus;
using amadeus.resources;
using Domain.DTO.Response;
using Domain.Enum;

namespace Services.IAmadeusServices
{
    public interface IFlightBookingEngineService
    {
        /// <summary>
        /// Retrieve flight offers from the Amadeus API.
        /// </summary>
        /// <param name="flightSearchRequestDto"></param>
        /// <returns></returns>
        Task<ResponseModel> GetFlightOffers(dynamic flightSearchRequestDto);

        /// <summary>
        /// Getting price for with respect to flight offer
        /// </summary>
        /// <param name="forceClass"></param>
        /// <param name="flightOffer"></param>
        /// <returns></returns>
        /// 
        Task<ResponseModel> FlightOffersPricing(bool? forceClass, dynamic flightOffer);

        /// <summary>
        /// Used to place a order with respect to flight offer pricing
        /// </summary>
        /// <param name="flightOrderDTO"></param>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        Task<ResponseModel> FlightOrdersApi(dynamic flightOrderDTO, string paymentIntentId, Guid? userId);

        /// <summary>
        /// Get flight order details by order Id 
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<ResponseModel> GetFlightOrderById(string orderId);

        /// <summary>
        /// Get flight upgradation for flight offer 
        /// </summary>
        /// <param name="forceClass"></param>
        /// <param name="flightOffer"></param>
        /// <returns></returns>
        Task<ResponseModel> FlightOffersUpselling(bool? forceClass, dynamic flightOffer, string pageType);

        /// <summary>
        /// API for cancel a flight order
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<ResponseModel> CancelFlightOrderById(string orderId);

        Task<ResponseModel> SendEmailForPnrDetails(object flightOrderedData);

        /// Enhanced email confirmation method that handles different trip types (one-way, round-trip, multi-city)
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="email"></param>
        /// <param name="contact"></param>
        /// <returns></returns>
        Task<bool> SendEnhancedEmailConfirmation(FlightOrderCreateQuery flightOrderedData, string email, string contact);


    }
}

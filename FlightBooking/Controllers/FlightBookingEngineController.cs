using amadeus.resources;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;
using Repository.Interface;
using Services.Common;
using Services.IAmadeusServices;
using Services.Implementation;
using Services.Interface;

namespace FlightBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightBookingEngineController : ControllerBase
    {
        private readonly ILogger<FlightBookingEngineController> _logger;
        private readonly IFlightBookingEngineService _flightBookingEngineService;
        private readonly IAirLinesMastersRepository _airLinesMastersRepository;
        private readonly IPaymentTransactionsRepository _paymentTransactionsRepository;
        private readonly IStripeService _stripeService;

        public FlightBookingEngineController(
            IFlightBookingEngineService flightBookingEngineService,
            ILogger<FlightBookingEngineController> logger,
            IAirLinesMastersRepository airLinesMastersRepository,
            IPaymentTransactionsRepository paymentTransactionsRepository,
            IStripeService stripeService)
        {
            _flightBookingEngineService = flightBookingEngineService;
            _logger = logger;
            _airLinesMastersRepository = airLinesMastersRepository;
            _paymentTransactionsRepository = paymentTransactionsRepository;
            _stripeService = stripeService;
        }

        /// <summary>
        /// The Flight Offers Search API searches over 400 airlines to find the cheapest flights for a given itinerary.
        /// </summary>
        /// <param name="flightRequest"></param>
        /// <returns></returns>
        [HttpPost("FlightOffersSearch")]
        public async Task<ResponseModel> GetFlightOffers([FromBody] dynamic flightRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields");

                    return new ResponseModel
                    {
                        Status = Status.Error, 
                        Message = "Provide Proper Input in fields",
                        Data = null,
                        StatusCode = 500
                    };
                }

                var result = await _flightBookingEngineService.GetFlightOffers(flightRequest);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineController while executing the GetFlightOffers function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// The price and availability of airfare fluctuate constantly, so it's necessary to confirm the real-time price before proceeding to book.
        /// </summary>
        /// <param name="forceClass"></param>
        /// <param name="flightOffer"></param>
        /// <returns></returns>
        [HttpPost("FlightOffersPrice")]
        public async Task<ResponseModel> FlightOffersPrice([FromQuery] bool? forceClass, [FromBody] dynamic flightOffer)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields",
                        Data = null,
                        StatusCode = 500
                    };
                }

                var result = await _flightBookingEngineService.FlightOffersPricing(forceClass, flightOffer);

                return result;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineController while executing the FlightOffersPrice function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Store the flight order details for processing once the payment has been successfully completed.
        /// </summary>
        /// <param name="flightOffersPricing"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveFlightOrder")]
        public async Task<ResponseModel> SaveFlightOrder([FromBody] dynamic flightOffersPricing, string sessionId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields",
                        Data = null,
                        StatusCode = 500
                    };
                }

                var result =  JsonFileUtils.WriteDynamicJsonObject(flightOffersPricing, sessionId,_logger);
                if (result != null)
                {
              
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Flight order details stored Successfully.",
                        Data = result,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Internal Server error.",
                        Data = null,
                        StatusCode = 500
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineController while executing the SaveFlightOrder function.");
                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Initiate the flight order process upon confirmation of payment status and retrieve the flight order response from the Amadeus API.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("IsBookingConfirmed")]
        public async Task<ResponseModel> IsBookingConfirmed(string sessionId,Guid? userId)
        {
            string paymentIntentId = "";
            try
            {
                paymentIntentId = _stripeService.GetPaymentIntentId(sessionId);
                string paymentStatus = await _paymentTransactionsRepository.Get(paymentIntentId);

                if (paymentStatus == "succeeded")
                {
                    dynamic flightOffersPricing = JsonFileUtils.ReadDynamicJsonObject(sessionId,_logger);
                    ResponseModel result = await _flightBookingEngineService.FlightOrdersApi(flightOffersPricing, paymentIntentId, userId);


                    //try{
                    //bool fileDelete = JsonFileUtils.DeleteJSONFile(sessionId, _logger);

                    //}
                    //catch(Exception ex)
                    //{
                    //    _logger.LogError(ex, "Error ====>");
                    //}

                    return result;  
                }
                else
                {
                    _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Failed");
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Payment failed! If any amount has been deducted from your account, please contact your bank immediately.",
                        Data = null,
                        StatusCode = 500
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Booking failed! If any funds were deducted from your account, It will be refunded within 3 to 4 business day");
                _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Failed");
         
                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "If any amount has been deducted from your account, please contact your bank immediately--",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Get the order details by order id
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpGet("GetFlightOrder")]
        public async Task<ResponseModel> GetFlightOrder(string orderId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields.");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields.",
                        Data = null,
                        StatusCode = 400
                    };
                }

                var result = await _flightBookingEngineService.GetFlightOrderById(orderId);

                return result;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineController while executing the GetFlightOrder function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }
        /// <summary>
        /// api for upgradation of class for particular flight offer
        /// </summary>
        /// <param name="forceClass"></param>
        /// <param name="flightOffer"></param>
        /// <returns></returns>
        [HttpPost("FlightOffersUpsell")]
        public async Task<ResponseModel> FlightOffersUpselling([FromQuery] bool? forceClass, [FromBody] dynamic flightOffer , string pagetype)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields",
                        Data = null,
                        StatusCode = 500
                    };
                }

                var result = await _flightBookingEngineService.FlightOffersUpselling(forceClass, flightOffer,pagetype );

                return result;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineController while executing the FlightOffersUpselling function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// API for cancel flight order through order ID
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpDelete("FlightOrderCancel")]
        public async Task<ResponseModel> CancelFlightOrder(string orderId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Provide Proper Input in fields.");

                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Provide Proper Input in fields.",
                        Data = null,
                        StatusCode = 500
                    };
                }

                var result = await _flightBookingEngineService.CancelFlightOrderById(orderId);

                return result;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineController while executing the CancelFlightOrder function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }


        /// <summary>
        /// Send the email for the Pnr data 
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="email"></param>
        /// <param name="contact"></param
        [HttpPost("SendEmailForPnr")]
        public async Task<ResponseModel> SendEmailForPnr(object flightOrderedData)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Provide Proper Input in fields.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Provide Proper Input in fields.",
                    Data = null,
                    StatusCode = 500
                };
            }

            var result = await _flightBookingEngineService.SendEmailForPnrDetails(flightOrderedData);

            return result;
        }
    }
}
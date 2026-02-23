using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Services.Interface;
using Stripe;
using Stripe.Checkout;

namespace Services.Implementation
{
    public class StripeService : IStripeService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeService> _logger;
        public StripeService(IConfiguration configuration, ILogger<StripeService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Successfully retrieved the URL for the Stripe-hosted checkout page from the Stripe session.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public ResponseModel StripeHostedCheckoutPageUrl(string amount)
        {
            try
            {
                StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];

                long unitAmount = (long)(Convert.ToDouble(amount) * 100);

                // Get dynamic base URL from environment or fallback to localhost
                var frontendBaseUrl = Environment.GetEnvironmentVariable("FRONTEND_BASE_URL")
                                      ?? _configuration["Stripe:FrontendBaseUrl"]
                                      ?? "http://localhost:4200";

                // Optional safety check
                if (!Uri.TryCreate(frontendBaseUrl, UriKind.Absolute, out var _))
                {
                    _logger.LogError("Invalid FRONTEND_BASE_URL: {BaseUrl}", frontendBaseUrl);
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "Invalid FRONTEND_BASE_URL configuration.",
                        StatusCode = 500
                    };
                }

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmount = unitAmount,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Flight Booking Payment"
                        }
                    },
                    Quantity = 1,
                },
            },
                    Mode = "payment",
                    SuccessUrl = $"{frontendBaseUrl}/#/PaymentSuccessful?sessionId={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"{frontendBaseUrl}/#/PaymentCancel",
                    CustomText = new SessionCustomTextOptions
                    {
                        Submit = new SessionCustomTextSubmitOptions
                        {
                            Message = "You will now be redirected to your booked itinerary page, where you can find all the details of your trip. Additionally, we will send you an email containing your ticket for easy reference. Keep an eye on your inbox!",
                        },
                    },
                };

                var service = new SessionService();
                var session = service.Create(options);

                return new ResponseModel
                {
                    Status = Status.Success,
                    Message = "The URL for the Stripe-hosted checkout page was successfully retrieved.",
                    Data = new { sessionId = session.Id, url = session.Url },
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in StripeHostedCheckoutPageUrl");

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
        /// Retrieve the payment intent ID from the session ID in the Stripe channel.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public string GetPaymentIntentId(string sessionId)
    {
        var sessionService = new Stripe.Checkout.SessionService();
        var session = sessionService.Get(sessionId);

        return session.PaymentIntentId;
    }


        /// <summary>
        /// Service for creating the 
        /// request for getting the refund
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        public ResponseModel CreateRefund(string paymentIntentId, long? amount = null)
        {
            try
            {
                StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];

                var options = new RefundCreateOptions
                {
                    PaymentIntent = paymentIntentId,
                    Amount = amount
                };
                var service = new RefundService();
                var refund = service.Create(options);
                return new ResponseModel
                {
                    Status = Status.Success,
                    Message = "Successfully refunded",
                    Data = refund,
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the StripeService while executing the CreateRefund function.");
                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }
    }
}


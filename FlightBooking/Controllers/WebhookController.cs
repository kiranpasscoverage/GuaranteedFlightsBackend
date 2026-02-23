using Domain.DTO.Stripe;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Repository.Interface;
using Stripe;
using System.Text.Json;

namespace FlightBooking.Controllers
{
    [Route("webhook")]
    [ApiController] 
    public class WebhookController : ControllerBase
    {
        private readonly IConfiguration Configuration;
        private readonly ILogger<WebhookController> _logger;
        private readonly IPaymentTransactionsRepository _paymentTransactionService;
        private readonly IPaymentTransactionsRepository _paymentTransactionsRepository;

        public WebhookController(IConfiguration configuration, ILogger<WebhookController> logger,
            IPaymentTransactionsRepository paymentTransactionService, IPaymentTransactionsRepository paymentTransactionsRepository)
        {
            Configuration = configuration;
            _logger = logger;
            _paymentTransactionService = paymentTransactionService;
            _paymentTransactionsRepository = paymentTransactionsRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Index()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            try
            {
                var endpointSecret = Configuration["Stripe:endpointSecret"];

                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    endpointSecret,
                    throwOnApiVersionMismatch: false // prevent version mismatch error
                );

                switch (stripeEvent.Type)
                {
                    case Events.PaymentIntentPaymentFailed:
                        // You can log or update DB here
                        _logger.LogInformation("Payment failed.");
                        return Ok(); // no redirect

                    case Events.PaymentIntentSucceeded:
                        await _paymentTransactionService.Insert(json);
                        var paymentIntent = new PaymentIntent();
                        string? paymentIntentId;
                        try
                        {
                             paymentIntent = (PaymentIntent)stripeEvent.Data.Object;

                             paymentIntentId = paymentIntent?.Id;
                        }
                        catch
                        {
                            paymentIntentId = "";
                        }
                       

                        if (!string.IsNullOrEmpty(paymentIntentId))
                        {
                            var paymentdetails = await _paymentTransactionService.checkpayementintentid(paymentIntentId);
                            if (paymentIntentId == paymentdetails)
                            {
                                await _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Success");
                            }
                            else
                            {
                                await _paymentTransactionService.Insert(json);
                            }
                        }

                        return Ok(); // no redirect

                    default:
                        _logger.LogWarning("Unhandled event type: {0}", stripeEvent.Type);
                        return Ok(); // always respond with 200 unless bad signature
                }
            }
            catch (StripeException e)
            {
                _logger.LogError("Stripe exception: {0}", e.Message);
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError("Webhook handling error: {0}", ex.Message);
                return BadRequest();
            }
        }


    }
}

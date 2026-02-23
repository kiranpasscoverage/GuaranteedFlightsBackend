using Domain.DTO.Payement;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;

namespace FlightBooking.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PaymentGatewayController : ControllerBase
    {
        private readonly IStripeService _stripeService;
        private readonly ILogger<PaymentGatewayController> _logger;
        public PaymentGatewayController(IStripeService stripeService, ILogger<PaymentGatewayController> logger)
        {
            _stripeService = stripeService;
            _logger = logger;
        }

        /// <summary> 
        /// Method to retrieve Stripe hosted page 
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        [HttpPost("PaymentGateway")]
        public ResponseModel CreateCheckoutSession([FromQuery] string amount)
        {
            try
            {
                var result = _stripeService.StripeHostedCheckoutPageUrl(amount);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentGatewayController while executing the CreateCheckoutSession function.");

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
        /// Method creating the request for 
        /// refunds amount in case of thw booking 
        /// failure
        /// </summary>
        /// <param name="refundRequest"></param>
        /// <returns></returns>
        [HttpPost("RefundAmount")]
        public ResponseModel RefundPayment([FromBody] RefundRequest refundRequest)
        {
            try
            {
                var refund = _stripeService.CreateRefund(refundRequest.PaymentIntentId, refundRequest.Amount);
                return refund;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the PaymentGatewayController while executing the RefundPayment function.");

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


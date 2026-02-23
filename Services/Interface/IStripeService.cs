using Domain.DTO.Response;

namespace Services.Interface
{
    public interface IStripeService
    {
        /// <summary>
        /// Successfully retrieved the URL for the Stripe-hosted checkout page from the Stripe session.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        ResponseModel StripeHostedCheckoutPageUrl(string amount);

        /// <summary>
        /// Retrieve the payment intent ID from the session ID in the Stripe channel.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        string GetPaymentIntentId(string sessionId);

        /// <summary>
        /// Method creating the request for 
        /// refunds amount in case of thw booking 
        /// </summary>
        /// <param name="paymentIntentId"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        ResponseModel CreateRefund(string paymentIntentId, long? amount);
    }
}

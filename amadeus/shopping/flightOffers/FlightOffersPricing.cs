using amadeus.exceptions;
using amadeus.resources;

namespace amadeus.shopping.flightOffers
{
    /// <summary>
    /// <para>
    /// A namespaced client for the
    /// <code>/v1/shopping/flight-offers/pricing></code> endpoints.
    /// </para>
    /// 
    /// <para>
    /// Access via the Amadeus client object
    /// </para>
    /// 
    /// <code>
    /// Amadeus amadeus = Amadeus.builder("clientId", "secret").build();
    /// amadeus.shopping.flightOffers.pricing;
    /// </code>
    /// </summary>
    public class FlightOffersPricing
    {
        internal Amadeus client { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="client"></param>
        public FlightOffersPricing(Amadeus client)
        {
            this.client = client;
        }

        /// <summary>
        /// <para>
        /// /shopping/flight-offers/pricing.
        /// </para>
        /// 
        /// <code>
        /// amadeus.shopping.flightOffers.pricing.postFlightOffersPricing(_params, body);
        /// </code>
        /// </summary>
        /// <param name="_params">The parameters to send to the API as a JSonObject</param>
        /// <param name="body"></param>
        /// <returns>An API response object</returns>
        public FlightOfferPricingOutput postFlightOffersPricing(Params _params, string body)
        {
            try
            {
                Response response = client.post("/v1/shopping/flight-offers/pricing", _params, body);

                return (FlightOfferPricingOutput)Resource.fromObject(response, typeof(FlightOfferPricingOutput));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// <para>
        /// /shopping/flight-offers/pricing.
        /// </para>
        /// 
        /// <code>
        /// amadeus.shopping.flightOffers.pricing.postFlightOffersPricing(body);
        /// </code>
        /// </summary>
        /// <param name="body">The body to send to the API as a JSonObject</param>
        /// <returns>An API response object</returns>
        public FlightOfferPricingOutput postFlightOffersPricing(string body)
        {
            try
            {
                Response response = client.post("/v1/shopping/flight-offers/pricing", body);

                return (FlightOfferPricingOutput)Resource.fromObject(response, typeof(FlightOfferPricingOutput));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// Convenience method for calling <code>post</code> without any parameters.
        /// <see cref="postFlightOffersPricing(Params, string)"/>
        /// </summary>
        /// <returns>An API response object</returns>
        public FlightOfferPricingOutput postFlightOffersPricing()
        {
            try
            {
                return postFlightOffersPricing(null, null);
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// Api for find upgradation of flight offer. 
        /// </summary>
        /// <param name="_params"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public FlightOffer[] postFlightOffersUpselling(Params _params, string body)
        {
            try
            {
                Response response = client.post("/v1/shopping/flight-offers/upselling", _params, body);

                return (FlightOffer[])Resource.fromArray(response, typeof(FlightOffer[]));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        public FlightOffer[] postFlightOffersUpselling(string body)
        {
            try
            {
                Response response = client.post("/v1/shopping/flight-offers/upselling", body);

                return (FlightOffer[])Resource.fromArray(response, typeof(FlightOffer[]));
            }
            catch (ResponseException)
            {
                throw;
            }
        }
        /// <summary>
        ///  Convenience method for calling <code>post</code> without any parameters.
        /// </summary>
        /// <returns></returns>
        public FlightOffer[] postFlightOffersUpselling()
        {
            try
            {
                return postFlightOffersUpselling(null, null);
            }
            catch (ResponseException)
            {
                throw;
            }
        }
    }
}

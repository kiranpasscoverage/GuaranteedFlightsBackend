using amadeus.exceptions;
using amadeus.resources;

namespace amadeus.shopping
{
    /// <summary>
    /// <para>
    /// A namespaced client for the
    /// <code>/v2/shopping/flight-offers></code> endpoints.
    /// </para>
    /// 
    /// <para>
    /// Access via the Amadeus client object
    /// </para>
    /// 
    /// <code>
    /// Amadeus amadeus = Amadeus.builder("clientId", "secret").build();
    /// amadeus.shopping.flight-offers;
    /// </code>
    /// </summary>
    public class FlightOffersSearch
    {
        internal Amadeus client { get; set; }

        public FlightOffersSearch(Amadeus client)
        {
            this.client = client;
        }

        /// <summary>
        /// <para>
        /// /shopping/flight-offers.
        /// </para>
        /// 
        /// <code>
        /// amadeus.shopping.flightOffers.getFlightOffers(Params.with("originLocationCode", "SYD").and("destinationLocationCode", "BKK").and("departureDate", "2022-03-01").and("adults", "1"));
        /// </code>
        /// 
        /// 
        /// </summary>
        /// <param name="_params">The parameters to send to the API</param>
        /// <returns>An API response object</returns>
        public FlightOffer[] getFlightOffers(Params _params)
        {
            try
            {
                string path = "/v2/shopping/flight-offers";
                Response response = client.get(path, _params);
                return (FlightOffer[])Resource.fromArray(response, typeof(FlightOffer[]));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// Convenience method for calling <code>get</code> without any parameters.
        /// <see cref="getFlightOffers(Params)"/>
        /// </summary>
        /// <returns>An API response object</returns>
        public FlightOffer[] getFlightOffers()
        {
            try
            {
                return getFlightOffers(null);
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// <para>
        /// /shopping/flight-offers.
        /// </para>
        /// 
        /// <code>
        /// amadeus.travel.flightOffers.postFlightOffers(body);
        /// </code>
        /// </summary>
        /// <param name="body">The parameters to send to the API as a JSonObject</param>
        /// <returns>An API response object</returns>
        public FlightOffer[] postFlightOffers(string body)
        {
            try
            {
                Response response = client.post("/v2/shopping/flight-offers", body);
                return (FlightOffer[])Resource.fromArray(response, typeof(FlightOffer[]));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// Convenience method for calling <code>post</code> without any parameters.
        /// <see cref="postFlightOffers(string)"/>
        /// </summary>
        /// <returns>An API response object</returns>
        public FlightOffer[] postFlightOffers()
        {
            try
            {
                return postFlightOffers(null);
            }
            catch (ResponseException)
            {
                throw;
            }
        }
    }
}

using amadeus.exceptions;
using amadeus.resources;

namespace amadeus.shopping
{
    /// <summary>
    /// <para>
    /// A namespaced client for the
    /// <code>/v1/shopping/seatmaps></code> endpoints. 
    /// </para>
    /// 
    /// <para>
    /// Access via the Amadeus client object
    /// </para>
    /// 
    /// <code>
    /// Amadeus amadeus = Amadeus.builder("clientId", "secret").build();
    /// amadeus.shopping.seatMap;
    /// </code>
    /// </summary>
    public class SeatMapDisplay
    {
        internal Amadeus client { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="client"></param>
        public SeatMapDisplay(Amadeus client)
        {
            this.client = client;
        }

        /// <summary>
        /// <para>
        /// /shopping/seatmaps.
        /// </para>
        /// 
        /// <code>
        /// amadeus.shopping.seatMaps.getSeatMap(Params.with("flightOrderId", "MlpZVkFMfFdBVFNPTnwyMDE1LTExLTAy"));
        /// </code>
        /// </summary>
        /// <param name="_params">The parameters to send to the API</param>
        /// <returns>An API response object</returns>
        public SeatMap[] getSeatMap(Params _params)
        {
            try
            {
                string path = "/v1/shopping/seatmaps";
                Response response = client.get(path, _params);
                return (SeatMap[])Resource.fromArray(response, typeof(SeatMap[]));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// Convenience method for calling <code>get</code> without any parameters.
        /// <see cref="getSeatMap(Params)"/>
        /// </summary>
        /// <returns>An API response object</returns>
        public SeatMap[] getSeatMap()
        {
            try
            {
                return getSeatMap(null);
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// <para>
        /// /shopping/seatmaps.
        /// </para>
        /// 
        /// <code>
        /// amadeus.shopping.seatMaps.postSeatMap(body);
        /// </code>
        /// </summary>
        /// <param name="body">The parameters to send to the API as a JSonObject</param>
        /// <returns>An API response object</returns>
        public SeatMap[] postSeatMap(string body)
        {
            try
            {
                Response response = client.post("/v1/shopping/seatmaps", body);
                return (SeatMap[])Resource.fromArray(response, typeof(SeatMap[]));
            }
            catch (ResponseException)
            {
                throw;
            }
        }

        /// <summary>
        /// Convenience method for calling <code>post</code> without any parameters.
        /// <see cref="postSeatMap(string)"/>
        /// </summary>
        /// <returns>An API response object</returns>
        public SeatMap[] postSeatMap()
        {
            try
            {
                return postSeatMap(null);
            }
            catch (ResponseException)
            {
                throw;
            }
        }
    }
}

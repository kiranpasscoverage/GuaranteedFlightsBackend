using amadeus.referenceData;

namespace amadeus
{
    /// <summary>
    /// ReferenceData
    /// 
    /// <para>
    /// A namespaced client for the
    /// <code>/v2/reference-data</code> endpoints.
    /// </para>
    /// 
    /// <para>Access via the Amadeus client object.</para>
    /// 
    /// <code>
    /// Amadeus amadeus = Amadeus.builder("clientId", "secret").build();
    /// amadeus.referenceData;
    /// </code>
    /// </summary>
    public class ReferenceData
    {
        internal Amadeus client { get; set; }

        /// <summary>
        /// A namespaced client for the
        /// <code>/v2/reference-data/urls</code> endpoints.
        /// </summary>
        /// <value>The urls.</value>
        public Urls urls { get; set; }

        /// <summary>
        /// A namespaced client for the
        /// <code>/v2/reference-data/locations</code> endpoints.
        /// </summary>
        /// <value>The urls.</value>
        public Locations locations { get; set; }

        /// <summary>
        /// A namespaced client for the
        /// <code>/v2/reference-data/airlines</code> endpoints.
        /// </summary>
        /// <value>The urls.</value>
        public Airlines airlines { get; set; }

        /// <summary>
        /// Initializes a new instance of the ReferenceData class.
        /// </summary>
        /// <param name="client">Client.</param>
        public ReferenceData(Amadeus client)
        {
            this.client = client;
            this.urls = new Urls(client);
            this.locations = new Locations(client);
            this.airlines = new Airlines(client);
        }

        /// <summary>
        /// A namespaced client for the
        /// <code>/v2/reference-data/location/:hotel_id</code> endpoints.
        /// </summary>
        /// <param name="locationId">Location identifier.</param>
        /// <returns>The location.</returns>
        public Location location(string locationId)
        {
            return new Location(client, locationId);
        }
    }
}

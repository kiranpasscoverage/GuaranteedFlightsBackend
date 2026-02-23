using System.Net;

namespace amadeus.util
{
    /// <summary>
    /// Web request extensions.
    /// </summary>
    public static class WebRequestExtensions
    {
        /// <summary>
        /// Gets the response without exception.
        /// </summary>
        /// <param name="request">Request.</param>
        /// <returns>The response without exception.</returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static WebResponse GetResponseWithoutException(this WebRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            try
            {
                return request.GetResponse();
            }
            catch (WebException e)
            {
                if (e.Response == null)
                {
                    throw;
                }

                return e.Response;
            }
        }
    }
}

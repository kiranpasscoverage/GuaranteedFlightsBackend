using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace FlightBooking.Common.Utilities
{
    public static class JsonHelperForObject
    {
        /// <summary>
        /// Safely deserializes JSON that may represent either a single object or an array
        /// into a List<T>.
        /// </summary>
        public static List<T> DeserializeToList<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<T>();

            try
            {
                var token = JToken.Parse(json);

                if (token.Type == JTokenType.Array)
                {
                    // JSON is already an array
                    return token.ToObject<List<T>>();
                }
                else if (token.Type == JTokenType.Object)
                {
                    // JSON is a single object, wrap it into a list
                    var single = token.ToObject<T>();
                    return new List<T> { single };
                }
                else
                {
                    throw new JsonSerializationException("Unexpected JSON format.");
                }
            }
            catch (JsonReaderException ex)
            {
                Console.WriteLine($"Invalid JSON: {ex.Message}");
                return new List<T>();
            }
        }
    }
}

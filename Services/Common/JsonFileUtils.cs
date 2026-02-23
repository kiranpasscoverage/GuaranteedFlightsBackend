using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;

namespace Services.Common
{
    public static class JsonFileUtils
    {
        /// <summary>
        /// Save the flight order JSON object to a JSON file.
        /// </summary>
        /// <param name="jsonObj"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        //public static bool WriteDynamicJsonObject(JObject jsonObj, string sessionId)
        //{
        //    using var streamWriter = File.CreateText(Directory.GetCurrentDirectory() + "\\AppData\\FlightBookingData\\FlightBookingData__" + sessionId + ".json");
        //    using var jsonWriter = new JsonTextWriter(streamWriter);
        //    jsonObj.WriteTo(jsonWriter);

        //    return true;
        //}



        //new sarthak
        public static bool WriteDynamicJsonObject(JObject jsonObj, string sessionId, ILogger logger)
        {
            try
            {
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "AppData", "FlightBookingData");
                string filePath = Path.Combine(folderPath, $"FlightBookingData__{sessionId}.json");

                // Ensure the folder exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Write the JSON object to file
                using var streamWriter = File.CreateText(filePath);
                using var jsonWriter = new JsonTextWriter(streamWriter);
                jsonObj.WriteTo(jsonWriter);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while writing JSON file for session ID: {SessionId}", sessionId);
                return true;
            }
        }



        /// <summary>
        /// Read the flight order JSON object from the JSON file.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        //public static dynamic ReadDynamicJsonObject(string sessionId)
        //{
        //    using (StreamReader r = new StreamReader(Directory.GetCurrentDirectory() + "\\AppData\\FlightBookingData\\FlightBookingData__" + sessionId + ".json"))
        //    {
        //        string json = r.ReadToEnd();
        //        return JsonConvert.DeserializeObject(json);
        //    }
        //}


        //new sarthak

        public static dynamic ReadDynamicJsonObject(string sessionId,ILogger _logger)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "AppData", "FlightBookingData");
            string filePath = Path.Combine(folderPath, $"FlightBookingData__{sessionId}.json");

            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("Session file not found: {FilePath}", filePath);
                    return null;
                }

                string json = File.ReadAllText(filePath);
                dynamic result = JsonConvert.DeserializeObject(json);

                _logger.LogInformation("Successfully read session file: {FileName}", Path.GetFileName(filePath));
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading session file: {FilePath}", filePath);
                return null;
            }
        }

        /// <summary>
        /// Delete the JSON file after the flight order has been placed.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        //public static bool DeleteJSONFile(string sessionId) {

        //    if (File.Exists(Directory.GetCurrentDirectory() + "\\AppData\\FlightBookingData\\FlightBookingData__" + sessionId + ".json"))
        //    {
        //        File.Delete(Directory.GetCurrentDirectory() + "\\AppData\\FlightBookingData\\FlightBookingData__" + sessionId + ".json");
        //    }

        //    return true;
        //}


        //new sarthak
        public static bool DeleteJSONFile(string sessionId, ILogger _logger)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "AppData", "FlightBookingData", $"FlightBookingData__{sessionId}.json");

            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("Delete requested, but file not found: {FilePath}", filePath);
                    return false;
                }

                File.Delete(filePath);
                _logger.LogInformation("Successfully deleted session file: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting session file: {FilePath}", filePath);
                return false;
            }
        }
    }
}

using Domain.DTO.Response;

namespace Services.IAmadeusServices
{
    public interface IAirlineService
    {
        /// <summary>
        /// The Airline Code Lookup API lets you find the name of an airline by its IATA or ICAO airline code. 
        /// You can search for multiple airline names by including various airline codes in the same request. 
        /// </summary>
        void FetchAirlineList();

        /// <summary>
        /// The  fetchcitylist function lets you find the name of an city by its IATA code. 
        /// You can search for multiple city names by including various city codes in the same request. 
        /// </summary>
        public void FetchCityList();

        /// <summary>
        /// The Flight Check-in Links API simplifies the check-in process easy by providing a direct links to the airline check-in page. 
        /// When given an airline code, the API provides a list of online check-in URLs in the traveler's preferred language.
        /// </summary>
        /// <param name="airlineCode"></param>
        /// <returns></returns>
        Task<ResponseModel> WebCheckIn(string airlineCode);
    }
}

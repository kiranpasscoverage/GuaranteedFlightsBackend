using amadeus;
using amadeus.resources;
using Domain.DTO.AirLines;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Services.IAmadeusServices;

namespace Services.AmadeusServices
{
    public class AirlineService : IAirlineService
    {
        private readonly ILogger<AirlineService> _logger;
        private readonly IAirLinesMastersRepository _airLinesMastersRepository;

        public AirlineService(ILogger<AirlineService> logger, IAirLinesMastersRepository airLinesMastersRepository)
        {
            _logger = logger;
            _airLinesMastersRepository = airLinesMastersRepository;
        }

        /// <summary>
        /// The Airline Code Lookup API lets you find the name of an airline by its IATA or ICAO airline code. 
        /// You can search for multiple airline names by including various airline codes in the same request. 
        /// </summary>
        public void FetchAirlineList()
        {
            Amadeus amadeus = Amadeus.builder().build();
            Airline[] airlines = amadeus.referenceData.airlines.get();

            _airLinesMastersRepository.InsertAirlineDetails(airlines);
        }

        /// <summary>
        /// The  fetchcitylist function lets you find the name of an city by its IATA code. 
        /// You can search for multiple city names by including various city codes in the same request. 
        /// </summary>
        public void FetchCityList()
        {
            Amadeus amadeus = Amadeus.builder().build();
            Location[] locations = amadeus.referenceData.locations.get(Params
                   .with("keyword", "US")
                   .and("subType", "AIRPORT")
                   .and("page[offset]", "0")
                   .and("page[limit]", "10000"));

            _airLinesMastersRepository.InsertCityDetails(locations);
        }
        /// <summary>
        /// The Flight Check-in Links API simplifies the check-in process easy by providing a direct links to the airline check-in page. 
        /// When given an airline code, the API provides a list of online check-in URLs in the traveler's preferred language. 
        /// </summary>
        /// <param name="airlineCode"></param>
        /// <returns></returns>
        public async Task<ResponseModel> WebCheckIn(string airlineCode)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();

                CheckinLink[] checkInLinks = amadeus.referenceData.urls.checkinLinks.get(Params.with("airlineCode", airlineCode));

                if (checkInLinks.Select(x => x.href) != null)
                {
                    var webcheckIn = checkInLinks.Select(checkInLink => new AirlineCodeResponseDTO
                    {
                        Type = checkInLink.type,
                        Id = checkInLink.id,
                        URL = checkInLink.href,
                        Channel = checkInLink.channel,
                    }).ToList();
                    
                    _logger.LogInformation(" Web CheckIn successful.");
                    
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Web CheckIn Successful.",
                        Data = webcheckIn,
                        StatusCode = 200
                    };

                }
                else
                {
                    _logger.LogInformation("There is an error encountered in the FlightService while executing theWebCheckIn function.");
                    
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "Web CheckIn Failed",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightService while executing the WebCheckIn function. (Amadeus Exceptions)");
                
                return new ResponseModel
                {
                    Status = Status.Success,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightService while executing the WebCheckIn function.");
                
                return new ResponseModel
                {
                    Status = Status.Success,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }
    }
}

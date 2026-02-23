using amadeus;
using Domain.Enum;
using Services.IAmadeusServices;
using amadeus.resources;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Domain.DTO.Response;
using Domain.DTO.Airport;

namespace Services.AmadeusServices
{
    public class AirportService : IAirportService
    {
        private readonly ILogger<AirportService> _logger;
        private readonly IConfiguration _configuration;

        public AirportService(ILogger<AirportService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// Returns a list of airports and cities matching a given keyword.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AirportSearch(string query)
        {
            try 
            {
                Location[] locations;
                Amadeus amadeus = Amadeus.builder().build();

                locations = amadeus.referenceData.locations.get(Params
                   .with("keyword", query)
                   .and("subType", "CITY,AIRPORT")
                   .and("countryCode","US"));

                if (locations != null)
                {
                    // Group locations by CityName and filter only those which have more than one location with the same CityName
                    var groupedLocations = locations
                        .GroupBy(location => location.address.cityName) // Group by CityName
                        .Where(group => group.Count() > 0) // Only groups with the same CityName
                        .Select(group => new
                        {
                            // Format CityName as "cityname (citycode - All Airports)" if there is more than one airport
                            CityName = group.Count() > 1
                                ? $"{group.Key} ({group.First().address.cityCode} - All Airports)"
                                : group.Key,

                            Locations = group.Select(location => new ResponseAirPortSearchDTO
                            {
                                Type = location.type,
                                SubType = location.subType,
                                Name = location.name,
                                DetailedName = location.detailedName,
                                TimeZoneOffset = location.timeZoneOffset,
                                IataCode = location.iataCode,
                                CityName = location.address.cityName, 
                                CityCode = location.address.cityCode,
                                CountryName = location.address.countryName,
                                CountryCode = location.address.countryCode,
                                RegionCode = location.address.regionCode
                            }).ToList()
                        })
                        .ToList();

                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "The details of locations with the same city name have been successfully retrieved.",
                        Data = groupedLocations,
                        StatusCode = 200
                    };
                }

                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        Message = "No airport details were found based on the provided query.",
                        Data = null,
                        StatusCode = 204
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirportService while executing the AirportSearch function (Amadeus).");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirportService while executing the AirportSearch function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary> 
        ///The API is utilized to find the closest airport.
        /// </summary>
        /// <param name="loactionCodeInputDTO"></param>
        /// <returns></returns>
        public async Task<ResponseModel> NearestAirport(LoactionCodeInputDTO loactionCodeInputDTO)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();

                var airports = amadeus.referenceData.locations.airports.get(Params
                    .with("longitude", loactionCodeInputDTO.Longitude)
                    .and("latitude", loactionCodeInputDTO.Latitude));

                var nearestAirport = airports.OrderBy(airport => airport.distance.value).FirstOrDefault();

                if (nearestAirport != null)
                {
                    var filteredData = new
                    {
                        nearestAirport.type,
                        nearestAirport.subType,
                        nearestAirport.name,
                        nearestAirport.detailedName,
                        nearestAirport.timeZoneOffset,
                        nearestAirport.iataCode,
                        nearestAirport.geoCode.latitude,
                        nearestAirport.geoCode.longitude,
                        nearestAirport.address.cityName,
                        nearestAirport.address.cityCode,
                        nearestAirport.address.countryName,
                        nearestAirport.address.countryCode,
                        nearestAirport.address.regionCode,
                        nearestAirport.distance.value,
                        nearestAirport.distance.unit,
                        nearestAirport.analytics.flights,
                        nearestAirport.analytics.travelers,
                        nearestAirport.relevance
                    };

                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Nearest Airport",
                        Data = filteredData,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "No data found for the specified parameters",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirportService while executing the NearestAirport function (Amadeus Exceptions).");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = ex.Message,
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirportService while executing the NearestAirport function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "An error occurred while processing the request",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

    }
}

using amadeus;
using amadeus.resources;
using Domain.DTO.FlightInspiration;
using Domain.DTO.Response;
using Domain.Enum;
using Microsoft.Extensions.Logging;
using Services.IAmadeusServices;

namespace Services.AmadeusServices
{
    public class FlightInspirationService : IFlightInspirationService
    {
        private readonly ILogger<FlightInspirationService> _logger;
        public FlightInspirationService(ILogger<FlightInspirationService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Get TOP USA locations.
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> GetTopUSALocation(DestinationInputDTO topDestinationRq)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();

                AirTraffic[] airTraffics = amadeus.travel.analytics.airTraffic.traveled.get(Params
                    .with("origin", topDestinationRq.Origin)
                    .and("maxPrice", topDestinationRq.MaxPrice));

                if (airTraffics != null && airTraffics.Length > 0)
                {
                    var filteredData = airTraffics.Select(traffic => new
                    {
                        traffic.type,
                        traffic.subType,
                        traffic.destination,
                        traffic.analytics.flights,
                        traffic.analytics.travelers
                    }).ToArray();


                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Successfully able to retrieve TOP USA locations.",
                        Data = filteredData,
                        StatusCode = 200
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "No data found for the specified parameters.",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightInspirationService while executing the GetTopUSALocation function (Amadeus Exception).");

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
                _logger.LogError(ex, "There is an error encountered in the FlightInspirationService while executing the GetTopUSALocation function.");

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
        /// Most booked destination of USA
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> MostBookedDestination(DestinationInputDTO topDestinationRq)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();

                var airTraffics = amadeus.travel.analytics.airTraffic.booked.get(Params
                    .with("origin", topDestinationRq.Origin)
                    .and("duration", topDestinationRq.MaxPrice));

                if (airTraffics != null && airTraffics.Length > 0)
                {

                    var filteredData = airTraffics.Select(traffic => new
                    {
                        traffic.type,
                        traffic.subType,
                        traffic.destination,
                        traffic.analytics.flights,
                        traffic.analytics.travelers
                    }).ToArray();

                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Successfully able to retrieve USA Most Booked Destination.",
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
                _logger.LogError(ex, "There is an error encountered in the FlightInspirationService while executing the MostBookedDestination function (Amadeus Exception).");

                return new ResponseModel
                {
                    Status = Status.Warning,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 404,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightInspirationService while executing the MostBookedDestination function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

    }
  }

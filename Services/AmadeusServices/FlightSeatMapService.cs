using amadeus.resources;
using amadeus;
using Domain.DTO.SeatMapDTO;
using Domain.DTO;
using Domain.Enum;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using Services.IAmadeusServices;
using Repository.Interface;
using Domain.DTO.Response;
using Domain.DTO.SeatMap;
using Twilio.TwiML.Voice;

namespace Services.AmadeusServices
{
    public class FlightSeatMapService : IFlightSeatMapService
    {
        private readonly ILogger<FlightSeatMapService> _logger;
        private readonly IAirLinesMastersRepository _airlineRepository;
        public FlightSeatMapService(ILogger<FlightSeatMapService> logger, IAirLinesMastersRepository airlineRepository)
        {
            _logger = logger;
            _airlineRepository = airlineRepository;
        }

        /// <summary>
        /// API to get seat deatails
        /// </summary>
        /// <param name="flightSeatMapsDTO"></param>
        /// <returns></returns>
        public async Task<ResponseModel> FlightSeatMaps(dynamic flightSeatMapsDTO)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();
                string jsonString = JsonConvert.SerializeObject(flightSeatMapsDTO);

                FlightOffer flight = JsonConvert.DeserializeObject<FlightOffer>(jsonString);

                var finalObj = new
                {
                    data = new[]
                    {
                        new
                        {
                            flight.type,
                            flight.id,
                            flight.instantTicketingRequired,
                            flight.lastTicketingDate,
                            flight.nonHomogeneous,
                            flight.numberOfBookableSeats,
                            flight.source,
                            flight.oneWay,
                            flight.validatingAirlineCodes,
                            flight.itineraries,
                            flight.price,
                            flight.disablePricing,
                            flight.paymentCardRequired,
                            pricingOptions = new {
                               fareType = new [] { "PUBLISHED" },
                               flight.pricingOptions.includedCheckedBagsOnly,
                               flight.pricingOptions.noRestrictionFare,
                               flight.pricingOptions.noPenaltyFare,
                               flight.pricingOptions.refundableFare
                            },
                            flight.travelerPricings,
                        }
                    }
                };
                
                int travelerIdCount = flight.travelerPricings.Count();
                string jsonString1 = JsonConvert.SerializeObject(finalObj);

                SeatMap[] SeatMapData = amadeus.shopping.seatmaps.postSeatMap(jsonString1);
                var d = JsonConvert.SerializeObject(SeatMapData);
                var availableSeatsCount = SeatMapData
                 .SelectMany(sm => sm.availableSeatsCounters) 
                 .Select(counter => counter.value) 
                 .Max();

                if (travelerIdCount>availableSeatsCount)
                {
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "The number of travelers exceeds the available seats on our current flight",
                        StatusCode = 400
                    };
                }
                if (SeatMapData != null)
                {
                    var result = SeatMapData.Select(sm => new SeatMapDTO
                    {
                        Id = sm.id,
                        Type = sm.type,

                        Decks = sm.decks.Select(d => new DeckDTO
                        {
                            WidthOfSeat = d.deckConfiguration.width,                //width of plan or no. of seats in row 
                            LengthOfSeat = d.deckConfiguration.length,              // length of plan or no. of seats in clom 
                            StrtSeatRow = d.deckConfiguration.startSeatRow,         //start of seat of plan 
                            EndSeatRow = d.deckConfiguration.endSeatRow,            //ending of seat with respect to row means last row 
                            StartOfWingsRow = d.deckConfiguration.startWingsRow,    // starting of wing with respect to row
                            EndOfWingsRow = d.deckConfiguration.endWingsRow,        // ending of wing with respect to row
                            exitRowsSeats = d.deckConfiguration.exitRowsX,          //exit window seats

                            Seats = d.seats.Select(se => new SeatDTO
                            {
                                Cordinates = new CordinatesDto                      //cordinate for seat
                                {
                                    x = se.coordinates.x,
                                    y = se.coordinates.y
                                },
                                Cabin = se.cabin,
                                Number = se.number,
                                CharacteristicsCodes = (se.characteristicsCodes),
                                TravelerPricing = se.travelerPricing.Select(tp => new SeatTravelerPricingDTO
                                {
                                    SeatAvailabilityStatus = tp.seatAvailabilityStatus,                            
                                    Price = new PriceDTO
                                    {

                                        currency = tp.price == null ? "USD" : tp.price.currency,
                                        total = tp.price == null ? "0" : tp.price.total,

                                    }
                                }).ToList(),
                            }).ToList(),

                        }).ToList(),
                    }).ToList();

                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Get SeatMap Data Successfully",
                        Data = result,
                        StatusCode = 200
                    };
                }
                
                else
                {
                    _logger.LogError("There is an error encountered in the FlightSeatMapService while executing the FlightSeatMaps function.");

                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "No SeatMap found",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightSeatMapService while executing the FlightSeatMaps function (Amadeus Exception).");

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
                _logger.LogError(ex, "There is an error encountered in the FlightSeatMapService while executing the FlightSeatMaps function.");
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

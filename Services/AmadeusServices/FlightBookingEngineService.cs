using amadeus;
using amadeus.resources;
using Domain.Enum;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Services.IAmadeusServices;
using Domain.DTO.Response;
using Repository.Interface;
using Domain.DTO.FlightBooking;
using FlightOffer = amadeus.resources.FlightOffer;
using Segment = amadeus.resources.Segment;
using Services.Interface;
using Domain.DTO.User;
using System.Globalization;
using System.Text;
using Domain.Model;
using amadeus.shopping;
using amadeus.referenceData;
using FlightBooking.Common.Utilities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Services.AmadeusServices
{
    public class FlightBookingEngineService : IFlightBookingEngineService
    {
        private readonly IConfiguration Configuration;
        private readonly ILogger<FlightBookingEngineService> _logger;
        private readonly IAirLinesMastersRepository _airLinesMastersRepository;
        private readonly IFlightOrdersRepository _flightOrdersRepository;
        private readonly IFlightOfferRepository _flightOfferRepository;
        private readonly IPaymentTransactionsRepository _paymentTransactionsRepository;
        private readonly ISegmentRepository _segmentRepository;
        private readonly IEmailService _emailService;
        private readonly IUserService _userService;
        private readonly ITravelerRepository _travelerRepository;
        private readonly ITravelerFlightOrderMapperRepository _travelerFlightOrderMapperRepository;
        private readonly IConfigTaxRepository _configTaxRepository;
        private readonly ICityMasterRepository _cityMasterRepository;
        private readonly IReferenceDataService _referenceDataService;
        public FlightBookingEngineService(
            IConfiguration configuration,
            ILogger<FlightBookingEngineService> logger,
            IAirLinesMastersRepository airLinesMastersRepository,
            IFlightOrdersRepository flightOrdersRepository,
            IFlightOfferRepository flightOfferRepository,
            IPaymentTransactionsRepository paymentTransactionsRepository,
            ISegmentRepository segmentRepository,
            IEmailService emailService,
            IUserService userService,
            ITravelerRepository travelerRepository,
            ITravelerFlightOrderMapperRepository travelerFlightOrderMapperRepository,
            IConfigTaxRepository configTaxRepository,
            IReferenceDataService referenceDataService,
            ICityMasterRepository cityMasterRepository)
        {
            Configuration = configuration;
            _logger = logger;
            _airLinesMastersRepository = airLinesMastersRepository;
            _flightOrdersRepository = flightOrdersRepository;
            _flightOfferRepository = flightOfferRepository;
            _paymentTransactionsRepository = paymentTransactionsRepository;
            _segmentRepository = segmentRepository;
            _emailService = emailService;
            _userService = userService;
            _travelerRepository = travelerRepository;
            _travelerFlightOrderMapperRepository = travelerFlightOrderMapperRepository;
            _configTaxRepository = configTaxRepository;
            _referenceDataService = referenceDataService;
            _cityMasterRepository = cityMasterRepository;
        }

        /// <summary>
        /// Retrieve flight offers from the Amadeus API.
        /// </summary>
        /// <param name="flightSearchRequestDto"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetFlightOffers(dynamic flightSearchRequestDto)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();
                var jsonString = JsonConvert.SerializeObject(flightSearchRequestDto);
                FlightSearchRequestDto flightSearchRequest = JsonConvert.DeserializeObject<FlightSearchRequestDto>(jsonString);
                string flightRq = JsonConvert.SerializeObject(flightSearchRequest);
                FlightOffer[] flights = amadeus.shopping.flightOffersSearch.postFlightOffers(flightRq).ToArray();

                if (flights != null && flights.Any())
                {
                    // Step 1: Load dictionaries once
                    var airlineDict = _referenceDataService.GetAirlineDictionary();
                    var cityDict = _referenceDataService.GetCityDictionary();

                    //Step 2: Map flight offers using dictionaries
                   var flightData = flights.Select(x => new
                   {
                       type = "flight-offer",
                       x.id,
                       x.source,
                       x.instantTicketingRequired,
                       x.nonHomogeneous,
                       x.oneWay,
                       x.lastTicketingDate,
                       x.numberOfBookableSeats,
                       x.itineraries,
                       x.price,
                       x.pricingOptions,
                       x.validatingAirlineCodes,
                       x.travelerPricings,

                       airlines = x.itineraries
                           .SelectMany(itiner => itiner.segments)
                           .Select(segment => new
                           {
                                    segment.carrierCode,
                                    CommonName = airlineDict.TryGetValue(segment.carrierCode, out var name)
                                   ? name
                                   : "Unknown Airline"
                           })
                           .Distinct()
                           .ToList(),

                       departureCitys = x.itineraries
                           .SelectMany(itiner => itiner.segments)
                           .Select(segment => new
                           {

                                segment.departure.iataCode,
                               CityName = cityDict.TryGetValue(segment.departure.iataCode, out var cityName)
                                   ? cityName
                                   : "Unknown City"
                           })
                           .Distinct()
                           .ToList(),

                       arrivalCitys = x.itineraries
                           .SelectMany(itiner => itiner.segments)
                           .Select(segment => new
                           {
                               segment.arrival.iataCode,
                               CityName = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName)
                                   ? cityName
                                   : "Unknown City"
                           })
                           .Distinct()
                           .ToList()
                   }).ToList();

                    // Step 3: Return response
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Flight offers data retrieved successfully.",
                        Data = flightData,
                        StatusCode = 200
                    };

                }

                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "No flight offers were found with the given parameters.",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the GetFlightOffers function (Amadeus Exception).");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Sorry, we couldn't find any flights",
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the GetFlightOffers function.");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Sorry, we couldn't find any flights",
                    Data = null,
                    StatusCode = 500
                };
            }
        }

        /// <summary>
        /// Getting price for with respect to flight offer
        /// </summary>
        /// <param name="forceClass"></param>
        /// <param name="flightOffer"></param>
        /// <returns></returns>
        public async Task<ResponseModel> FlightOffersPricing(bool? forceClass, dynamic flightOffer)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();
                string input = JsonConvert.SerializeObject(flightOffer);

                List<FlightOffer> flightOfferPrice;

                // Try deserializing as a list
                try
                {
                    flightOfferPrice = JsonConvert.DeserializeObject<List<FlightOffer>>(input);
                    // Use the helper instead of directly deserializing
                    //flightOfferPrice = JsonHelperForObject.DeserializeToList<FlightOffer>(input);
                }
                catch (JsonSerializationException)
                {
                    // If deserialization as a list fails, try deserializing as a single object
                    var singleFlightOffer = JsonConvert.DeserializeObject<FlightOffer>(input);
                    flightOfferPrice = new List<FlightOffer> { singleFlightOffer };
                }

                var flightOfferPriceRequestBody = new
                {
                    data = new
                    {
                        type = "flight-offers-pricing",
                        flightOffers = flightOfferPrice.Select(x => new
                        {
                            x.type,
                            x.id,
                            x.instantTicketingRequired,
                            x.lastTicketingDate,
                            x.nonHomogeneous,
                            x.numberOfBookableSeats,
                            x.source,
                            x.oneWay,
                            x.validatingAirlineCodes,
                            x.itineraries,
                            x.price,
                            pricingOptions = new
                            {
                                fareType = new[] { "PUBLISHED" },
                                x.pricingOptions.includedCheckedBagsOnly,
                                x.pricingOptions.noRestrictionFare,
                                x.pricingOptions.noPenaltyFare,
                                x.pricingOptions.refundableFare
                            },
                            x.travelerPricings
                        }).ToArray()
                    }
                };

                input = JsonConvert.SerializeObject(flightOfferPriceRequestBody);
                FlightOfferPricingOutput flightOfferPricingOutput;

                if (forceClass != null)
                {
                    Params Newparams = Params.with("forceClass", forceClass.ToString());
                    flightOfferPricingOutput = amadeus.shopping.flightOffers.pricing.postFlightOffersPricing(Newparams, input);
                }
                else
                {
                    flightOfferPricingOutput = amadeus.shopping.flightOffers.pricing.postFlightOffersPricing(input);
                }

                if (flightOfferPricingOutput.response.statusCode == 200)
                {
                    // Get reference data dictionaries once
                    var airlineDict = _referenceDataService.GetAirlineDictionary();
                    var cityDict = _referenceDataService.GetCityDictionary();

                    // Flatten all segments once
                    var allSegments = flightOfferPricingOutput.flightOffers
                        .SelectMany(fo => fo.itineraries)
                        .SelectMany(itin => itin.segments)
                        .ToList();

                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Get Flight Offers Pricing Data Successfully",
                        Data = new
                        {
                            flightOfferPricingOutput.type,
                            flightOfferPricingOutput.flightOffers,
                            flightOfferPricingOutput.bookingRequirements,

                            airlines = allSegments
                                .Select(s => new
                                {
                                    carrierCode = s.carrierCode,
                                    AirlineName = airlineDict.TryGetValue(s.carrierCode, out var name) ? name : "Unknown Airline"
                                })
                                .Distinct()
                                .ToList(),

                            departureCitys = allSegments
                                .Select(s => new
                                {
                                    s.departure.iataCode,
                                    CityName = cityDict.TryGetValue(s.departure.iataCode, out var cityName) ? cityName : "Unknown City"
                                })
                                .Distinct()
                                .ToList(),

                            arrivalCitys = allSegments
                                .Select(s => new
                                {
                                    s.arrival.iataCode,
                                    CityName = cityDict.TryGetValue(s.arrival.iataCode, out var cityName) ? cityName : "Unknown City"
                                })
                                .Distinct()
                                .ToList()
                        },
                        StatusCode = 200
                    };
                }

                else
                {
                    flightOfferPricingOutput.response.statusCode = 400;
                    flightOfferPricingOutput.response.result = "No Flight Offer For This Selction";

                }

                return null;
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "An error occurred while calling amadeus flight orders API (Amadeus Exception).");

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Error ocured while calling amedeus api",
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the FlightOffersPricing function.");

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
        /// Used to place a order with respect to flight offer pricing
        /// </summary>
        /// <param name="flightOrderDTO"></param>
        /// <param name="paymentIntentId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> FlightOrdersApi(dynamic flightOrderDTO, string paymentIntentId, Guid? userId)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();
                string jsonString = JsonConvert.SerializeObject(flightOrderDTO);

                FlightOrderCreateQuery flightOrderCreate =  JsonConvert.DeserializeObject<FlightOrderCreateQuery>(jsonString);
                string contact = flightOrderCreate.contacts[0].phones[0].number;
                string email = flightOrderCreate.contacts[0].emailAddress;

                var finalObj = new
                {
                    data = new
                    {
                        type = "flight-order",
                        flightOffers =
                            flightOrderCreate.flightOffers.Select(x => new
                            {
                                x.type,
                                x.id,
                                x.instantTicketingRequired,
                                x.lastTicketingDate,
                                x.nonHomogeneous,
                                x.numberOfBookableSeats,
                                x.source,
                                x.oneWay,
                                x.validatingAirlineCodes,
                                x.itineraries,
                                x.price,
                                pricingOptions = new
                                {
                                    fareType = new[] { "PUBLISHED" },
                                    x.pricingOptions.includedCheckedBagsOnly,
                                    x.pricingOptions.noRestrictionFare,
                                    x.pricingOptions.noPenaltyFare,
                                    x.pricingOptions.refundableFare
                                },
                                x.travelerPricings,
                            }).ToArray(),
                        flightOrderCreate.travelers,
                        remarks = new { },
                        ticketingAgreement = new
                        {
                            option = "DELAY_TO_CANCEL",
                            delay = "6D"
                        },
                        flightOrderCreate.contacts
                    }
                };

              

                string jsonString1 = JsonConvert.SerializeObject(finalObj);

                FlightOrderCreateQuery flightOrderedData = amadeus.booking.flightOrder.postFlightOrderManagement(jsonString1);
                if (flightOrderedData.id != null)
                {
                   await _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Success");
                }
                else
                {
                    await _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Failed");
                }
                var useremail = await _userService.FindByEmailID(email);
                if (useremail != null)
                {
                    userId = useremail.Id;
                }
                #region Auto signup if user is not exist
                if (userId == null)
                {
                    int index = email.IndexOf('@');
                    string username = (index > -1) ? email.Substring(0, index) : email;
                    var confirmation = await _userService.FindByEmailID(username);
                    if (confirmation != null)
                    {
                        username = flightOrderedData.travelers[0].name.firstName + username;
                    }

                    AutoSignupDTO autoSignupDTO = new AutoSignupDTO();
                    autoSignupDTO.FirstName = flightOrderedData.travelers[0].name.firstName;
                    autoSignupDTO.LastName = flightOrderedData.travelers[0].name.lastName;
                    autoSignupDTO.UserName = username;
                    autoSignupDTO.MobileNumber = contact;
                    autoSignupDTO.EmailId = email;
                    autoSignupDTO.Telephone = contact;
                    autoSignupDTO.DateOfBirth = DateTime.Parse(flightOrderedData.travelers[0].dateOfBirth);
                    autoSignupDTO.Gender = flightOrderedData.travelers[0].gender;
                    var users = await _userService.AutoSignupTraveler(autoSignupDTO);
                    userId = users.Id;
                }
                #endregion

               

                if (flightOrderedData != null)
                {

                    Guid outputFlightOrder = await _flightOrdersRepository.Insert(flightOrderedData);

                    if (outputFlightOrder != Guid.Empty)
                    {
                        bool paymentResponse = await _paymentTransactionsRepository.Update(outputFlightOrder, paymentIntentId);

                        foreach (FlightOffer flightOffer in flightOrderedData.flightOffers)
                        {
                            Guid outputFlightOffer = await _flightOfferRepository.Insert(flightOffer, outputFlightOrder);

                            if (outputFlightOffer != Guid.Empty)
                            {
                                foreach (Segment segment in flightOffer.itineraries.FirstOrDefault().segments)
                                {
                                    await _segmentRepository.Insert(segment, outputFlightOffer, flightOffer.travelerPricings.FirstOrDefault().fareDetailsBySegment.FirstOrDefault().fareBasis);
                                }

                               
                            }
                        }
                        var travelerlist = await _travelerRepository.GetTravelerByassociatedId(userId);
                        Guid inserttraveler = Guid.Empty;
                        foreach (TravelerElement traveler in flightOrderedData.travelers)
                        {
                            if (!(travelerlist.Select(x => x.FirstName).Contains(traveler.name.firstName) && travelerlist.Select(x => x.LastName).Contains(traveler.name.lastName)))
                            {
                                inserttraveler = await _travelerRepository.InsertTravelerData(traveler, userId);
                                await _travelerFlightOrderMapperRepository.InsertTravelerMapperData(inserttraveler, outputFlightOrder, userId);
                            }
                           

                        }
                        if (inserttraveler == Guid.Empty)
                        {
                            await _travelerFlightOrderMapperRepository.InsertTravelerMapperData(Guid.Empty, outputFlightOrder, userId);
                        }

                    }

                    //foreach (var offer in flightOrderedData.flightOffers)
                    //{
                    //    foreach (var itinerary in offer.itineraries)
                    //    {
                    //        foreach (var segment in itinerary.segments)
                    //        {
                    //            // Replace carrierCode with airline's business name
                    //            segment.carrierCode =  _airLinesMastersRepository
                    //                .SearchByAirlineCode(segment.carrierCode)
                    //                .Select(x => x.BusinessName)
                    //                .FirstOrDefault();

                    //            // Replace IATA codes with city names for departure and arrival
                    //            segment.departure.iataCode = _airLinesMastersRepository
                    //                .SearchByCityCode(segment.departure.iataCode)
                    //                .Select(x => x.CityName)
                    //                .FirstOrDefault();

                    //            segment.arrival.iataCode = _airLinesMastersRepository
                    //                .SearchByCityCode(segment.arrival.iataCode)
                    //                .Select(x => x.CityName)
                    //                .FirstOrDefault();

                    //        }
                    //    }
                    //}
                    
                    var transformdata = flightOrderedData;
                    #region email send for flight confirmation

                    var emailStatus = await SendEnhancedEmailConfirmation(flightOrderedData, email, contact);
                    if (emailStatus)
                    {
                        _emailService.SendEmail("anil.par@cisinlabs.com", "Flight Booking Confirmation step 6", "mail sent");
                    }
                    else
                    {
                        _emailService.SendEmail("anil.par@cisinlabs.com", "Flight Booking Confirmation step 5", "mail not sent");
                    }
                    #endregion
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "flight Ordered Successfully",
                        Data = transformdata,
                        StatusCode = 200
                    };

                }
                else
                {
                    await _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Failed");
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "flight booking failed if any amount is deducted, a refund will be issued within 3 to 4 business days.",
                        Data = null,
                        StatusCode = 500
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                await  _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Failed");

                string friendlyMessage = "We couldn't complete your booking. Please try again or choose a different flight.";

                // Optionally: Map known Amadeus errors to specific user messages
                if (ex.Message.Contains("Could not sell segment"))
                {
                    friendlyMessage = "Sorry, the selected flight segment is no longer available.";
                }
                else if (ex.Message.Contains("not priced") && ex.Message.Contains("flightOffers"))
                {
                    friendlyMessage = "Some passenger details were not matched with the flight pricing. Please try selecting the flight again.";
                }
                else if (ex.Message.Contains("VALIDATION_ERROR"))
                {
                    friendlyMessage = "There was a validation issue while processing your booking. Please review the traveler information.";
                }

                _logger.LogError(ex, friendlyMessage + " :  " + "There is an error encountered in the FlightBookingEngineService while executing the FlightOrdersApi function. (Amadeus Exception).");
                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = friendlyMessage.ToString(),
                    Data = null,
                    StatusCode = 500 // Internal Server Error
                };
            }
            catch (Exception ex)
            {
                await  _paymentTransactionsRepository.UpdateBookingStatus(paymentIntentId, "Failed");


                string friendlyMessage = "We couldn't complete your booking. Please try again or choose a different flight.";

                // Optionally: Map known Amadeus errors to specific user messages
                if (ex.Message.Contains("Could not sell segment"))
                {
                    friendlyMessage = "Sorry, the selected flight segment is no longer available.";
                }
                else if (ex.Message.Contains("not priced") && ex.Message.Contains("flightOffers"))
                {
                    friendlyMessage = "Some passenger details were not matched with the flight pricing. Please try selecting the flight again.";
                }
                else if (ex.Message.Contains("VALIDATION_ERROR"))
                {
                    friendlyMessage = "There was a validation issue while processing your booking. Please review the traveler information.";
                }

                _logger.LogError(ex, friendlyMessage + " :  " + "There is an error encountered in the FlightBookingEngineService while executing the FlightOrdersApi function. (Amadeus Exception).");
                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = friendlyMessage.ToString(),
                    Data = null,
                    StatusCode = 500 // Internal Server Error
                };
            }
        }

        /// <summary>
        /// Get the order details by order id
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetFlightOrderById(string orderId)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();
                var flightOrderCreateQuery = amadeus.booking.flightOrder.getFlightOrderManagement(Params
                .with("flight-orderId", orderId));
                if (flightOrderCreateQuery.id != null)
                {
                    _logger.LogInformation("Flight Order retrieved successfully.");
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Flight Order retrieved successfully.",
                        Data = flightOrderCreateQuery,
                        StatusCode = 200
                    };
                }
                else
                {
                    _logger.LogInformation(" There is an error encountered in the FlightBookingEngineService while executing the GetFlightOrderById function.");
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "No data found related to this Order ID",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the GetFlightOrderById function. (Amadeus Exceptions)");
                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "No data found related to this Order ID",
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the GetFlightOrderById function.");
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
        /// These api is used to update the flight offer above its cabin. 
        /// </summary>
        /// <param name="forceClass"></param>
        /// <param name="flightOffer"></param>
        /// <param name="pageType"></param>
        /// <returns></returns>
        public async Task<ResponseModel> FlightOffersUpselling(bool? forceClass, dynamic flightOffer, string pageType)
        {
            try
            {
                // Step 1: Load dictionaries once
                var airlineDict = _referenceDataService.GetAirlineDictionary();
                var cityDict = _referenceDataService.GetCityDictionary();

                var amadeus = Amadeus.builder().build();

                // Deserialize dynamic input into FlightOffer
                FlightOffer singleFlightOffer = JsonConvert.DeserializeObject<FlightOffer>(JsonConvert.SerializeObject(flightOffer));

                var flightOfferUpsellingRequestBody = new
                {
                    data = new
                    {
                        type = "flight-offers-upselling",
                        flightOffers = new[]
                        {
                    new
                    {
                        type = singleFlightOffer.type,
                        id = singleFlightOffer.id,
                        instantTicketingRequired = singleFlightOffer.instantTicketingRequired,
                        lastTicketingDate = singleFlightOffer.lastTicketingDate,
                        nonHomogeneous = singleFlightOffer.nonHomogeneous,
                        numberOfBookableSeats = singleFlightOffer.numberOfBookableSeats,
                        source = singleFlightOffer.source,
                        oneWay = singleFlightOffer.oneWay,
                        validatingAirlineCodes = singleFlightOffer.validatingAirlineCodes,
                        itineraries = singleFlightOffer.itineraries,
                        price = singleFlightOffer.price,
                        pricingOptions = new
                        {
                            fareType = new[] { "PUBLISHED" },
                            includedCheckedBagsOnly = singleFlightOffer.pricingOptions.includedCheckedBagsOnly,
                            noRestrictionFare = singleFlightOffer.pricingOptions.noRestrictionFare,
                            noPenaltyFare = singleFlightOffer.pricingOptions.noPenaltyFare,
                            refundableFare = singleFlightOffer.pricingOptions.refundableFare
                        },
                        travelerPricings = singleFlightOffer.travelerPricings
                    }
                }
                    }
                };

                var flightRq = JsonConvert.SerializeObject(flightOfferUpsellingRequestBody);
                FlightOffer[] flightOfferUpsellingOutput;

                if (forceClass.HasValue)
                {
                    var newParams = Params.with("forceClass", forceClass.ToString());
                    flightOfferUpsellingOutput = amadeus.shopping.flightOffers.pricing.postFlightOffersUpselling(newParams, flightRq).ToArray();
                }
                else
                {
                    flightOfferUpsellingOutput = amadeus.shopping.flightOffers.pricing.postFlightOffersUpselling(flightRq).ToArray();
                }

                if (flightOfferUpsellingOutput.Any())
                {
                    // Filter the offers based on pageType
                    var filteredOffers = FilterFlightOffers(flightOfferUpsellingOutput, singleFlightOffer, pageType);

                    // Prepare additional data
                    var airlines = filteredOffers
                        .SelectMany(fo => fo.itineraries.SelectMany(it => it.segments))
                        .Select(segment => new
                        {
                            //carrierCode = segment.carrierCode,
                            //AirlineName = _airLinesMastersRepository.SearchByAirlineCode(segment.carrierCode).FirstOrDefault()?.CommonName
                            carrierCode= segment.carrierCode,
                            AirlineName = airlineDict.TryGetValue(segment.carrierCode, out var name)
                            ? name
                            : "Unknown Airline"
                        })
                        .Distinct()
                        .ToList();

                    var departureCities = filteredOffers
                        .SelectMany(fo => fo.itineraries.SelectMany(it => it.segments))
                        .Select(segment => new
                        {
                            iataCode=segment.departure.iataCode,
                            CityName= cityDict.TryGetValue(segment.departure.iataCode, out var cityName)
                         ? cityName
                         : "Unknown City"
                        })
                        .Distinct()
                        .ToList();

                    var arrivalCities = filteredOffers
                        .SelectMany(fo => fo.itineraries.SelectMany(it => it.segments))
                        .Select(segment => new
                        {
                            //iataCode = segment.arrival.iataCode,
                            //CityName = _airLinesMastersRepository.SearchByCityCode(segment.arrival.iataCode).FirstOrDefault()?.CityName
                            iataCode=segment.arrival.iataCode,
                            CityName = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName)
                            ? cityName
                            : "Unknown City"
                        })
                        .Distinct()
                        .ToList();

                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Successfully retrieved flight price upselling data.",
                        Data = new
                        {
                            FlightOffers = filteredOffers,
                            Airlines = airlines,
                            DepartureCities = departureCities,
                            ArrivalCities = arrivalCities
                        },
                        StatusCode = 200
                    };
                }

                // Handle the case when no offers are found
                var airlinesCode = singleFlightOffer.itineraries
                    .SelectMany(it => it.segments)
                    .Select(segment => new
                    {
                        //carrierCode = segment.carrierCode,
                        //AirlineName = _airLinesMastersRepository.SearchByAirlineCode(segment.carrierCode).FirstOrDefault()?.CommonName
                        carrierCode = segment.carrierCode,
                        AirlineName = airlineDict.TryGetValue(segment.carrierCode, out var name)
                      ? name
                      : "Unknown Airline"
                    })
                    .Distinct()
                    .ToList();

                var departureCitiesCode = singleFlightOffer.itineraries
                    .SelectMany(it => it.segments)
                    .Select(segment => new
                    {
                        //iataCode = segment.departure.iataCode,
                        //CityName = _airLinesMastersRepository.SearchByCityCode(segment.departure.iataCode).FirstOrDefault()?.CityName
                        iataCode= segment.departure.iataCode,
                        CityName = cityDict.TryGetValue(segment.departure.iataCode, out var cityName)
                ? cityName
                : "Unknown City"

                    })
                    .Distinct()
                    .ToList();

                var arrivalCitiesCode = singleFlightOffer.itineraries
                    .SelectMany(it => it.segments)
                    .Select(segment => new
                    {
                         iataCode = segment.arrival.iataCode,
                        //CityName = _airLinesMastersRepository.SearchByCityCode(segment.arrival.iataCode).FirstOrDefault()?.CityName
                        CityName = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName)
                        ? cityName
                        : "Unknown City"

                    })
                    .Distinct()
                    .ToList();

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "No flight offers found with the given record.",
                    Data = new
                    {
                        FlightOffers = singleFlightOffer,
                        Airlines = airlinesCode,
                        DepartureCities = departureCitiesCode,
                        ArrivalCities = arrivalCitiesCode
                    },
                    StatusCode = 400
                };
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                _logger.LogError(ex, "An error occurred while calling Amadeus flight price upselling API.");

                // Step 1: Load dictionaries once
                var airlineDict = _referenceDataService.GetAirlineDictionary();
                var cityDict = _referenceDataService.GetCityDictionary();


                FlightOffer flightOffers = JsonConvert.DeserializeObject<FlightOffer>(JsonConvert.SerializeObject(flightOffer));

                var airlines = flightOffers.itineraries
                    .SelectMany(it => it.segments)
                    .Select(segment => new
                    {
                        carrierCode = segment.carrierCode,
                       //AirlineName = _airLinesMastersRepository.SearchByAirlineCode(segment.carrierCode).FirstOrDefault()?.CommonName
                       AirlineName = airlineDict.TryGetValue(segment.carrierCode, out var name)
                       ? name
                    : "Unknown Airline"

                    })
                    .Distinct()
                    .ToList();

                var departureCities = flightOffers.itineraries
                    .SelectMany(it => it.segments)
                    .Select(segment => new
                    {
                        iataCode = segment.departure.iataCode,
                        //CityName = _airLinesMastersRepository.SearchByCityCode(segment.departure.iataCode).FirstOrDefault()?.CityName
                        CityName = cityDict.TryGetValue(segment.departure.iataCode, out var cityName) ? cityName: "Unknown City"
                    })
                    .Distinct()
                    .ToList();

                var arrivalCities = flightOffers.itineraries
                    .SelectMany(it => it.segments)
                    .Select(segment => new
                    {
                        iataCode = segment.arrival.iataCode,
                        //CityName = _airLinesMastersRepository.SearchByCityCode(segment.arrival.iataCode).FirstOrDefault()?.CityName
                        CityName = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName) ? cityName : "Unknown City"
                    })
                    .Distinct()
                    .ToList();

                return new ResponseModel
                {
                    Status = Status.Error,
                    Message = "Error occurred while calling Amadeus API.",
                    Data = new
                    {
                        FlightOffers = flightOffers,
                        Airlines = airlines,
                        DepartureCities = departureCities,
                        ArrivalCities = arrivalCities
                    },
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An internal error occurred while executing the FlightOffersUpselling function.");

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
        /// method to filter requests based on page number and generate responses accordingly
        /// </summary>
        /// <param name="offers"></param>
        /// <param name="originalOffer"></param>
        /// <param name="pageType"></param>
        /// <returns></returns>
        private List<FlightOffer> FilterFlightOffers(FlightOffer[] offers, FlightOffer originalOffer, string pageType)
        {
            List<FlightOffer> filteredOffers;

            if (pageType == "FILTER")
            {
                var requestedCabin = originalOffer.travelerPricings
                    .SelectMany(tp => tp.fareDetailsBySegment)
                    .Select(fd => fd.cabin)
                    .Distinct()
                    .FirstOrDefault();

                filteredOffers = offers
                    .Where(offer => offer.price.Base != originalOffer.price.Base)
                    .Where(offer => offer.travelerPricings
                        .SelectMany(tp => tp.fareDetailsBySegment)
                        .Any(fd =>
                            (requestedCabin == "ECONOMY" && (fd.cabin == "ECONOMY" || fd.cabin == "PREMIUM_ECONOMY")) ||
                            (requestedCabin == "PREMIUM_ECONOMY" && (fd.cabin == "PREMIUM_ECONOMY" || fd.cabin == "BUSINESS")) ||
                            (requestedCabin == "BUSINESS" && (fd.cabin == "BUSINESS" || fd.cabin == "FIRST")) ||
                            (requestedCabin == "FIRST" && fd.cabin == "FIRST")
                        ))
                    .Select(x =>
                    {
                        foreach (var traveler in x.travelerPricings)
                        {
                            if (traveler.travelerType == "INFANT")
                            {
                                traveler.travelerType = "SEATED_INFANT";
                            }
                        }

                        return new FlightOffer
                        {
                            type = x.type,
                            id = x.id,
                            instantTicketingRequired = x.instantTicketingRequired,
                            lastTicketingDate = x.lastTicketingDate,
                            nonHomogeneous = x.nonHomogeneous,
                            numberOfBookableSeats = x.numberOfBookableSeats,
                            source = x.source,
                            oneWay = x.oneWay,
                            validatingAirlineCodes = x.validatingAirlineCodes,
                            itineraries = x.itineraries,
                            price = x.price,
                            pricingOptions = new PricingOptions
                            {
                                includedCheckedBagsOnly = x.pricingOptions.includedCheckedBagsOnly,
                                noRestrictionFare = x.pricingOptions.noRestrictionFare,
                                noPenaltyFare = x.pricingOptions.noPenaltyFare,
                                refundableFare = x.pricingOptions.refundableFare
                            },
                            travelerPricings = x.travelerPricings
                        };
                    })
                    .ToList();

                if (filteredOffers.Any())
                {
                    filteredOffers.Insert(0, originalOffer);
                }
                else
                {
                    filteredOffers.Add(originalOffer);
                }
            }
            else if (pageType == "TICKETSUMMARY")
            {
                var requestedCabin = originalOffer.travelerPricings
                    .SelectMany(tp => tp.fareDetailsBySegment)
                    .Select(fd => fd.cabin)
                    .Distinct()
                    .FirstOrDefault();

                filteredOffers = offers
                    .Where(offer => offer.travelerPricings
                        .SelectMany(tp => tp.fareDetailsBySegment)
                        .Any(fd =>
                            (requestedCabin == "ECONOMY" && (fd.cabin == "ECONOMY" || fd.cabin == "PREMIUM_ECONOMY")) ||
                            (requestedCabin == "PREMIUM_ECONOMY" && (fd.cabin == "PREMIUM_ECONOMY" || fd.cabin == "BUSINESS")) ||
                            (requestedCabin == "BUSINESS" && (fd.cabin == "BUSINESS" || fd.cabin == "FIRST")) ||
                            (requestedCabin == "FIRST" && fd.cabin == "FIRST")
                        ))
                    .Select(x =>
                    {
                        foreach (var traveler in x.travelerPricings)
                        {
                            if (traveler.travelerType == "INFANT")
                            {
                                traveler.travelerType = "SEATED_INFANT";
                            }
                        }

                        return new FlightOffer
                        {
                            type = x.type,
                            id = x.id,
                            instantTicketingRequired = x.instantTicketingRequired,
                            lastTicketingDate = x.lastTicketingDate,
                            nonHomogeneous = x.nonHomogeneous,
                            numberOfBookableSeats = x.numberOfBookableSeats,
                            source = x.source,
                            oneWay = x.oneWay,
                            validatingAirlineCodes = x.validatingAirlineCodes,
                            itineraries = x.itineraries,
                            price = x.price,
                            pricingOptions = new PricingOptions
                            {
                                includedCheckedBagsOnly = x.pricingOptions.includedCheckedBagsOnly,
                                noRestrictionFare = x.pricingOptions.noRestrictionFare,
                                noPenaltyFare = x.pricingOptions.noPenaltyFare,
                                refundableFare = x.pricingOptions.refundableFare
                            },
                            travelerPricings = x.travelerPricings
                        };
                    })
                    .ToList();

                if (filteredOffers.Any())
                {
                    filteredOffers.Insert(0, originalOffer);
                }
            }
            else
            {
                filteredOffers = offers.ToList();
            }

            return filteredOffers;
        }
        /// <summary>
        /// Confirmation of flight sent to user  
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="email"></param>
        /// <param name="contact"></param>
        /// <returns></returns>

        /// <summary>
        /// Confirmation of flight sent to user  
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="email"></param>
        /// <param name="contact"></param>
        /// <returns></returns>
        public async Task<bool> SendEmailConfirmation(FlightOrderCreateQuery flightOrderedData, string email, string contact)
        {
            try
            {
                // Step 1: Load dictionaries once
                var airlineDict = _referenceDataService.GetAirlineDictionary();
                var cityDict = _referenceDataService.GetCityDictionary();


                if (flightOrderedData.id != null)
                {
                    string emailTemplate = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "AppData", "wwwroot", "Template", "EmailTemplateFlightConf.html"));

                    string flightDetailsTemplate = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "AppData", "wwwroot", "Template", "RepeatingPortion.html"));

                    StringBuilder flightDetailsBuilder = new StringBuilder();

                    foreach (var flightOffer in flightOrderedData.flightOffers)
                    {
                        string currentFlightDetails = flightDetailsTemplate;

                        var sourcecode = flightOffer.itineraries.SelectMany(x => x.segments).Select(y => y.departure.iataCode).FirstOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{Src}", sourcecode);

                        var destinationCode = flightOffer.itineraries.SelectMany(x => x.segments).Select(y => y.arrival.iataCode).LastOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{Dest}", destinationCode);

                        var itineraries = flightOffer.itineraries;

                        foreach (var itinerary in itineraries)
                        {
                            foreach (var segment in itinerary.segments)
                            {
                                var flightduration = segment.duration;
                                if (!string.IsNullOrEmpty(flightduration))
                                {
                                    var regex = new System.Text.RegularExpressions.Regex(@"PT(\d+H)?(\d+M)?");
                                    var match = regex.Match(flightduration);
                                    var hours = match.Groups[1].Value.Replace("H", "");
                                    var minutes = match.Groups[2].Value.Replace("M", "");

                                    string formattedDuration = "";
                                    if (!string.IsNullOrEmpty(hours))
                                    {
                                        formattedDuration += $"{hours} hr(s) ";
                                    }
                                    if (!string.IsNullOrEmpty(minutes))
                                    {
                                        formattedDuration += $"{minutes} min(s)";
                                    }

                                    currentFlightDetails = currentFlightDetails.Replace("{Flight Time}", formattedDuration);
                                }

                                var departureTime = segment.departure.at;
                                DateTime parsedDepartureTime;
                                if (DateTime.TryParseExact(departureTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDepartureTime))
                                {
                                    string formattedDepartureTime = parsedDepartureTime.ToString("hh:mm tt, dddd, dd MMMM yyyy", CultureInfo.InvariantCulture);
                                    currentFlightDetails = currentFlightDetails.Replace("{Departure Time}", formattedDepartureTime);
                                }

                                var arrivalTime = segment.arrival.at;
                                DateTime parsedArrivalTime;
                                if (DateTime.TryParseExact(arrivalTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedArrivalTime))
                                {
                                    string formattedArrivalTime = parsedArrivalTime.ToString("hh:mm tt, dddd, dd MMMM yyyy", CultureInfo.InvariantCulture);
                                    currentFlightDetails = currentFlightDetails.Replace("{Arrival Time}", formattedArrivalTime);
                                }

                                var baggageDetails = flightOffer.travelerPricings
                                    .SelectMany(x => x.fareDetailsBySegment)
                                    .Select(fds => fds.includedCheckedBags)
                                    .FirstOrDefault();

                                if (baggageDetails != null)
                                {
                                    var checkedBags = baggageDetails.quantity > 0 ? baggageDetails.quantity.ToString() : "No checked baggage included";
                                    currentFlightDetails = currentFlightDetails.Replace("{Checked Baggage}", checkedBags);

                                    var carryOnBag = baggageDetails.weight > 0 ? $"{baggageDetails.weight} kg" : "No carry-on baggage included";
                                    currentFlightDetails = currentFlightDetails.Replace("{Carry On Baggage}", carryOnBag);
                                }
                                else
                                {
                                    currentFlightDetails = currentFlightDetails.Replace("{Checked Baggage}", "No checked baggage included");
                                    currentFlightDetails = currentFlightDetails.Replace("{Carry On Baggage}", "No carry-on baggage included");
                                }
                            }
                        }

                        //var sourceCityName = _airLinesMastersRepository.SearchByCityCode().Select(x => x.CityName).FirstOrDefault();
                        var sourceCityName = cityDict.TryGetValue(sourcecode, out var cityName) ? cityName : "Unknown City";
                        currentFlightDetails = currentFlightDetails.Replace("{Src Name}", sourceCityName);

                        // var destCityName = _airLinesMastersRepository.SearchByCityCode(destinationCode).Select(x => x.CityName).FirstOrDefault();
                        var destCityName = cityDict.TryGetValue(destinationCode, out var cityName1) ? cityName : "Unknown City";
                        currentFlightDetails = currentFlightDetails.Replace("{Dest Name}", destCityName);

                        var terminal = flightOffer.itineraries.SelectMany(x => x.segments).Select(y => y.departure.terminal).FirstOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{Terminal}", terminal);

                        var terminalA = flightOffer.itineraries.SelectMany(x => x.segments).Select(y => y.arrival.terminal).FirstOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{TerminalA}", terminalA);

                        var cabinClass = flightOffer.travelerPricings.SelectMany(x => x.fareDetailsBySegment).Select(x => x.cabin).FirstOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{Class}", cabinClass);

                        var seatStatus = string.Join(", ", flightOffer.travelerPricings.SelectMany(x => x.fareDetailsBySegment).Select(x => x.additionalServices?.chargeableSeatNumber ?? string.Empty).Where(x => !string.IsNullOrEmpty(x)));

                        if (!string.IsNullOrEmpty(seatStatus))
                        {
                            currentFlightDetails = currentFlightDetails.Replace("{SeatDisplay}", "Seat");

                            var seatNumbers = string.Join(", ", flightOffer.travelerPricings.SelectMany(x => x.fareDetailsBySegment).Select(x => x.additionalServices?.chargeableSeatNumber).Where(x => x != null));
                            currentFlightDetails = currentFlightDetails.Replace("{Seat}", seatNumbers);
                        }
                        else
                        {
                            currentFlightDetails = currentFlightDetails.Replace("{SeatDisplay}", " ");
                        }

                        var flightCode = flightOffer.itineraries.SelectMany(x => x.segments).Select(y => y.carrierCode).FirstOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{FlightCode}", flightCode);

                        var datetime = flightOffer.itineraries.SelectMany(x => x.segments).Select(y => y.departure.at).FirstOrDefault();
                        DateTime dateTime = DateTime.ParseExact(datetime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

                        string formattedDate = dateTime.ToString("dddd, dd MMMM yyyy 'at' hh:mm tt", CultureInfo.InvariantCulture);
                        currentFlightDetails = currentFlightDetails.Replace("{Book Date}", formattedDate);

                        var airlineName = _airLinesMastersRepository.SearchByAirlineCode(flightCode).Select(x => x.BusinessName).FirstOrDefault();
                        currentFlightDetails = currentFlightDetails.Replace("{Airline Name}", airlineName);

                        flightDetailsBuilder.Append(currentFlightDetails);


                        decimal basePrice = flightOffer.price.Base != null ? Convert.ToDecimal(flightOffer.price.Base) : 0;
                        decimal refundableTaxes = flightOffer.price.refundableTaxes != null ? Convert.ToDecimal(flightOffer.price.refundableTaxes) : 0;

                        decimal totalTaxes = 0;
                        if (flightOffer.price.taxes != null && flightOffer.price.taxes.Any())
                        {
                            totalTaxes = flightOffer.price.taxes.Sum(tax => Convert.ToDecimal(tax.amount));
                        }

                        string emailBody = emailTemplate.Replace("{FlightDetails}", flightDetailsBuilder.ToString());


                        var firstFlightOffer = flightOrderedData.flightOffers.FirstOrDefault();
                        decimal fair = 0;
                        foreach (var offer in flightOrderedData.flightOffers)
                        {
                            fair += Convert.ToDecimal(offer.price.grandTotal);
                        }
                        var finalFair = await _configTaxRepository.CalculateTaxForAmount(fair);

                        emailBody = emailBody.Replace("{TotalTaxes}", totalTaxes > 0 ? totalTaxes.ToString("C", CultureInfo.InvariantCulture) : "Taxes not applicable");
                        emailBody = emailBody.Replace("{RefundableTaxes}", refundableTaxes > 0 ? refundableTaxes.ToString("C", CultureInfo.InvariantCulture) : "No refundable taxes");
                        emailBody = emailBody.Replace("{BasePrice}", basePrice > 0 ? basePrice.ToString("C", CultureInfo.InvariantCulture) : "Base price not available");
                        emailBody = emailBody.Replace("{Basic Fair}", finalFair.totalAmount.ToString());
                        emailBody = emailBody.Replace("{User Id}", flightOrderedData.id);
                        emailBody = emailBody.Replace("{Email}", email);
                        emailBody = emailBody.Replace("{Password}", Configuration["AutoSignupUserDetails:Passkey"]);
                        emailBody = emailBody.Replace("{ServerUrl}", Configuration["EmailTemplateLogo:ApiUrl"]);
                        emailBody = emailBody.Replace("{Contact}", contact);
                        emailBody = emailBody.Replace("{Confirmation Code}", flightOrderedData.id);
                        emailBody = emailBody.Replace("{Class}", cabinClass);
                        var resetLink = _userService.LinkResetPasswordAfterBooking(email);
                        emailBody = emailBody.Replace("{resetLink}", resetLink);
                        emailBody = emailBody.Replace("{TaxesDetails}", flightDetailsBuilder.ToString());
                        var userName = flightOrderedData.travelers[0].name.firstName;
                        emailBody = emailBody.Replace("{User Name}", userName);

                        var emailconfirmation = _emailService.SendEmail(email, "Booking Confirmed", emailBody);
                        return true;
                    }
                    return false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the GetFlightOrderById function");
                return false;
            }
        }

        /// <summary>
        /// New enhanced email confirmation method that handles different trip types (one-way, round-trip, multi-city)
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="email"></param>
        /// <param name="contact"></param>
        /// <returns></returns>
        public  async Task<bool> SendEnhancedEmailConfirmation(FlightOrderCreateQuery flightOrderedData, string email, string contact)
        {
            try
            {
                if (flightOrderedData.id == null)
                {
                    return false;
                }

                // Read the new email template
                string emailTemplate = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "AppData", "wwwroot", "Template", "NewFlightConfirmationTemplate.html"));
                string tripSectionTemplate = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "AppData", "wwwroot", "Template", "TripSectionTemplate.html"));

                StringBuilder tripDetailsBuilder = new StringBuilder();

                // Determine trip type and organize data accordingly
                var tripType = DetermineTripType(flightOrderedData.flightOffers);
                
                if (tripType == "ONE_WAY")
                {
                    // For one-way trips, show all travelers together
                    tripDetailsBuilder.Append(await GenerateOneWayTripSection(flightOrderedData, tripSectionTemplate));
                }
                else if (tripType == "ROUND_TRIP")
                {
                    // For round-trip, show outbound and return separately
                    tripDetailsBuilder.Append(await GenerateRoundTripSections(flightOrderedData, tripSectionTemplate));
                }
                else // MULTI_CITY
                {
                    // For multi-city, show each segment separately
                    tripDetailsBuilder.Append(await GenerateMultiCitySections(flightOrderedData, tripSectionTemplate));
                }

                // Calculate fare details
                decimal totalFare = 0;
                decimal totalBasePrice = 0;
                decimal totalTaxes = 0;
                decimal totalRefundableTaxes = 0;

                foreach (var flightOffer in flightOrderedData.flightOffers)
                {
                    totalFare += Convert.ToDecimal(flightOffer.price.grandTotal);
                    totalBasePrice += Convert.ToDecimal(flightOffer.price.Base ?? "0");

                    if (flightOffer.travelerPricings != null)
                    {
                        foreach (var traveler in flightOffer.travelerPricings)
                        {
                            if (traveler.price?.taxes != null)
                            {
                                totalTaxes += traveler.price.taxes.Sum(tax => Convert.ToDecimal(tax.amount));
                            }
                        }
                    }


                    if (flightOffer.price.refundableTaxes != null)
                    {
                        totalRefundableTaxes += Convert.ToDecimal(flightOffer.price.refundableTaxes);
                    }
                }


                var finalFare = await _configTaxRepository.CalculateTaxForAmount(totalFare);
                var platformFee = finalFare.taxes.FirstOrDefault()?.PercentageAmount??0;
                var GrandTotal = totalBasePrice + totalTaxes + totalRefundableTaxes + platformFee;




                // Get server URL for logo and assets
                var serverUrl = Configuration["EmailTemplateLogo:ApiUrl"];
                

                // Replace placeholders in the main template
                string emailBody = emailTemplate
                    .Replace("{TripDetails}", tripDetailsBuilder.ToString())
                    .Replace("{User Name}", flightOrderedData.travelers[0].name.firstName)
                    .Replace("{Confirmation Code}", flightOrderedData.id)
                    .Replace("{Email}", email)
                    .Replace("{Contact}", contact)
                    .Replace("{ServerUrl}", serverUrl)
                    .Replace("{BasePrice}", totalBasePrice > 0 ? totalBasePrice.ToString() : "Base price not available")
                    .Replace("{TotalTaxes}", totalTaxes > 0 ? totalTaxes.ToString() : "Taxes not applicable")
                    .Replace("{PlatformFee}", platformFee.ToString()) 
                    .Replace("{RefundableTaxes}", totalRefundableTaxes > 0 ? totalRefundableTaxes.ToString() : "No refundable taxes")
                    .Replace("{Basic Fair}", finalFare.totalAmount.ToString()) 
                    .Replace("{GrandTotal}", GrandTotal.ToString());
                   

                // Add reset password link
                var resetLink = _userService.LinkResetPasswordAfterBooking(email);
                emailBody = emailBody.Replace("{resetLink}", resetLink);

                // Send the email
                var emailConfirmation = _emailService.SendEmail(email, "Flight Booking Confirmation", emailBody);
                return emailConfirmation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending enhanced email confirmation");
                return false;
            }
        }

        /// <summary>
        /// Determines the trip type based on flight offers
        /// </summary>
        /// <param name="flightOffers"></param>
        /// <returns></returns>
        private string DetermineTripType(List<FlightOffer> flightOffers)
        {
            //if (flightOffers.Count == 1)
            //{
                //var offer = flightOffers[0];
                if (flightOffers.Count == 1)
                {
                    return "ONE_WAY";
                }   
                else if (flightOffers.Count == 2)
                {
                    return "ROUND_TRIP";
                }
                else
                {
                    return "MULTI_CITY";
                }
            //}
            //else
            //{
            //    return "MULTI_CITY";
            //}
        }

        /// <summary>
        /// Generates trip section for one-way flights
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="tripSectionTemplate"></param>
        /// <returns></returns>
        

        private async Task<string> GenerateOneWayTripSection(FlightOrderCreateQuery flightOrderedData, string tripSectionTemplate)
        {
            // Step 1: Load dictionaries once
            var airlineDict = _referenceDataService.GetAirlineDictionary();
            var cityDict = _referenceDataService.GetCityDictionary();

            var flightOffer = flightOrderedData.flightOffers;

            var segmentHtmlList = new List<string>();

            // Sort flight offers by their earliest departure time for chronological order
            var flightOffersWithDates = new List<(FlightOffer offer, DateTime earliestDeparture, int originalIndex)>();

            for (int i = 0; i < flightOffer.Count; i++)
            {
                DateTime earliestDeparture = DateTime.MaxValue;

                // Find the earliest departure time across all segments in this flight offer
                foreach (var itinerary in flightOffer[i].itineraries)
                {
                    foreach (var segment in itinerary.segments)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(segment.departure?.at))
                            {
                                var departureTime = DateTime.ParseExact(segment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                if (departureTime < earliestDeparture)
                                {
                                    earliestDeparture = departureTime;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to parse departure time for segment: {ex.Message}");
                        }
                    }
                }

                flightOffersWithDates.Add((flightOffer[i], earliestDeparture, i));
            }

            // Sort flight offers by their earliest departure time
            var sortedFlightOffers = flightOffersWithDates
                .OrderBy(x => x.earliestDeparture)
                .ToList();

            // Process flight offers in chronological order
            for (int i = 0; i < sortedFlightOffers.Count; i++)
            {
                var currentFlightOffer = sortedFlightOffers[i].offer;

                // Sort itineraries by departure time with proper error handling
                var sortedItineraries = currentFlightOffer.itineraries
                    .OrderBy(it => 
                    {
                        try
                        {
                            var firstSegment = it.segments?.FirstOrDefault();
                            if (firstSegment != null && !string.IsNullOrEmpty(firstSegment.departure?.at))
                            {
                                return DateTime.ParseExact(firstSegment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                            }
                            return DateTime.MaxValue;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to parse departure time for itinerary: {ex.Message}");
                            return DateTime.MaxValue;
                        }
                    })
                    .ToList();

                foreach (var itinerary in sortedItineraries)
                {
                    // Sort segments within each itinerary by departure time
                    var sortedSegments = itinerary.segments
                        .OrderBy(seg => 
                        {
                            try
                            {
                                if (!string.IsNullOrEmpty(seg.departure?.at))
                                {
                                    return DateTime.ParseExact(seg.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                }
                                return DateTime.MaxValue;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogWarning($"Failed to parse segment departure time: {ex.Message}");
                                return DateTime.MaxValue;
                            }
                        })
                        .ToList();

                    foreach (var segment in sortedSegments)
                    {
                        //var departureCity = _airLinesMastersRepository.SearchByCityCode(segment.departure.iataCode).FirstOrDefault()?.CityName ?? segment.departure.iataCode;
                        //var arrivalCity = _airLinesMastersRepository.SearchByCityCode(segment.arrival.iataCode).FirstOrDefault()?.CityName ?? segment.arrival.iataCode;
                        //var airlineName = _airLinesMastersRepository.SearchByAirlineCode(segment.carrierCode).FirstOrDefault()?.BusinessName ?? segment.carrierCode;

                        var departureCity = cityDict.TryGetValue(segment.departure.iataCode, out var cityName) ? cityName : "Unknown City";
                        var arrivalCity = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName1) ? cityName : "Unknown City";
                        var airlineName = airlineDict.TryGetValue(segment.carrierCode, out var name) ? name : "Unknown Airline";

                        var departureTime = DateTime.ParseExact(segment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                        var arrivalTime = DateTime.ParseExact(segment.arrival.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

                        var baggageDetails = currentFlightOffer.travelerPricings
                            .SelectMany(x => x.fareDetailsBySegment)
                            .FirstOrDefault(fds => fds.segmentId == segment.id)?.includedCheckedBags;

                        var checkedBaggage = baggageDetails?.quantity > 0 ? $"{baggageDetails.quantity} piece(s)" : "No checked baggage included";
                        var carryOnBaggage = baggageDetails?.weight > 0 ? $"{baggageDetails.weight} kg" : "No carry-on baggage included";

                        var cabinClass = currentFlightOffer.travelerPricings
                            .SelectMany(x => x.fareDetailsBySegment)
                            .FirstOrDefault(fds => fds.segmentId == segment.id)?.cabin ?? "ECONOMY";

                        // Generate traveler rows with dynamic traveler types from flight offer
                        var travelerRows = GenerateTravelerRowsWithTypes(flightOrderedData.travelers, flightOrderedData.id, currentFlightOffer);

                        var segmentHtml = tripSectionTemplate
                            .Replace("{TripHeader}", $"One-Way Flight: {departureCity} to {arrivalCity}")
                            .Replace("{DepartureCode}", segment.departure.iataCode)
                            .Replace("{DepartureCity}", departureCity)
                            .Replace("{DepartureTime}", departureTime.ToString("hh:mm tt, MMM dd, yyyy", CultureInfo.InvariantCulture))
                            .Replace("{DepartureTerminal}", segment.departure.terminal ?? "TBD")
                            .Replace("{ArrivalCode}", segment.arrival.iataCode)
                            .Replace("{ArrivalCity}", arrivalCity)
                            .Replace("{ArrivalTime}", arrivalTime.ToString("hh:mm tt, MMM dd, yyyy", CultureInfo.InvariantCulture))
                            .Replace("{ArrivalTerminal}", segment.arrival.terminal ?? "TBD")
                            .Replace("{FlightDuration}", FormatDuration(segment.duration))
                            .Replace("{FlightNumber}", $"{segment.carrierCode}{segment.number}")
                            .Replace("{AirlineName}", airlineName)
                            .Replace("{CabinClass}", cabinClass)
                            .Replace("{AircraftType}", segment.aircraft?.code ?? "N/A")
                            .Replace("{CheckedBaggage}", checkedBaggage)
                            .Replace("{CarryOnBaggage}", carryOnBaggage)
                            .Replace("{TravelerRows}", travelerRows);

                        segmentHtmlList.Add(segmentHtml);
                    }
                }
            }

            return string.Join("<hr/>", segmentHtmlList); // separate legs with horizontal line
        }


        /// <summary>
        /// Generates trip sections for round-trip flights
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="tripSectionTemplate"></param>
        /// <returns></returns>


        private async Task<string> GenerateRoundTripSections(FlightOrderCreateQuery flightOrderedData, string tripSectionTemplate)
        {
            // Step 1: Load dictionaries once
            var airlineDict = _referenceDataService.GetAirlineDictionary();
            var cityDict = _referenceDataService.GetCityDictionary();

            var sectionsBuilder = new StringBuilder();

            // Determine which flight offer is outbound and which is return based on departure dates
            var flightOffersWithDates = new List<(FlightOffer offer, DateTime earliestDeparture, int originalIndex)>();
            
            for (int i = 0; i < flightOrderedData.flightOffers.Count; i++)
            {
                var flightOffer = flightOrderedData.flightOffers[i];
                DateTime earliestDeparture = DateTime.MaxValue;
                
                // Find the earliest departure time across all segments in this flight offer
                foreach (var itinerary in flightOffer.itineraries)
                {
                    foreach (var segment in itinerary.segments)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(segment.departure?.at))
                            {
                                var departureTime = DateTime.ParseExact(segment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                if (departureTime < earliestDeparture)
                                {
                                    earliestDeparture = departureTime;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to parse departure time for segment: {ex.Message}");
                        }
                    }
                }
                
                flightOffersWithDates.Add((flightOffer, earliestDeparture, i));
            }
            
            // Sort flight offers by their earliest departure time (outbound first, return second)
            var sortedFlightOffers = flightOffersWithDates
                .OrderBy(x => x.earliestDeparture)
                .ToList();
            
            // Process flight offers in chronological order (earliest departure = outbound, latest = return)
            for (int i = 0; i < sortedFlightOffers.Count; i++)
            {
                var boundType = i == 0 ? "Outbound Flight" : "Return Flight";
                AppendSegmentSection(sortedFlightOffers[i].offer, boundType);
            }

            // Helper function for generating segments
            void AppendSegmentSection(FlightOffer flightOffer, string tripLabel)
            {
                var travelerRows = GenerateTravelerRowsWithTypes(flightOrderedData.travelers, flightOrderedData.id, flightOffer);

                // Sort itineraries by departure time with proper error handling
                var sortedItineraries = flightOffer.itineraries
                    .OrderBy(it => 
                    {
                        try
                        {
                            // Use the first segment's departure time for sorting
                            var firstSegment = it.segments?.FirstOrDefault();
                            if (firstSegment != null && !string.IsNullOrEmpty(firstSegment.departure?.at))
                            {
                                return DateTime.ParseExact(firstSegment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                            }
                            return DateTime.MaxValue; // Put invalid dates at the end
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to parse departure time for itinerary: {ex.Message}");
                            return DateTime.MaxValue; // Put parsing errors at the end
                        }
                    })
                    .ToList();

                foreach (var itinerary in sortedItineraries)
                {
                    // Sort segments within each itinerary by departure time
                    var sortedSegments = itinerary.segments
                        .OrderBy(seg => 
                        {
                            try
                            {
                                if (!string.IsNullOrEmpty(seg.departure?.at))
                                {
                                    return DateTime.ParseExact(seg.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                }
                                return DateTime.MaxValue;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogWarning($"Failed to parse segment departure time: {ex.Message}");
                                return DateTime.MaxValue;
                            }
                        })
                        .ToList();

                    foreach (var segment in sortedSegments)
                    {
                        var departureCity = cityDict.TryGetValue(segment.departure.iataCode, out var cityName) ? cityName : "Unknown City";
                        var arrivalCity = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName1) ? cityName : "Unknown City";
                        var airlineName = airlineDict.TryGetValue(segment.carrierCode, out var name) ? name : "Unknown Airline";

                        var departureTime = DateTime.ParseExact(segment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                        var arrivalTime = DateTime.ParseExact(segment.arrival.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

                        var fareDetail = flightOffer.travelerPricings
                            .SelectMany(x => x.fareDetailsBySegment)
                            .FirstOrDefault(fds => fds.segmentId == segment.id);

                        var baggage = fareDetail?.includedCheckedBags;
                        var cabinClass = fareDetail?.cabin ?? "ECONOMY";

                        var checkedBaggage = baggage?.quantity > 0 ? $"{baggage.quantity} piece(s)" : "No checked baggage included";
                        var carryOnBaggage = baggage?.weight > 0 ? $"{baggage.weight} kg" : "No carry-on baggage included";

                        sectionsBuilder.Append(tripSectionTemplate
                            .Replace("{TripHeader}", $"{tripLabel}: {departureCity} to {arrivalCity}")
                            .Replace("{DepartureCode}", segment.departure.iataCode)
                            .Replace("{DepartureCity}", departureCity)
                            .Replace("{DepartureTime}", departureTime.ToString("hh:mm tt, MMM dd, yyyy", CultureInfo.InvariantCulture))
                            .Replace("{DepartureTerminal}", segment.departure.terminal ?? "TBD")
                            .Replace("{ArrivalCode}", segment.arrival.iataCode)
                            .Replace("{ArrivalCity}", arrivalCity)
                            .Replace("{ArrivalTime}", arrivalTime.ToString("hh:mm tt, MMM dd, yyyy", CultureInfo.InvariantCulture))
                            .Replace("{ArrivalTerminal}", segment.arrival.terminal ?? "TBD")
                            .Replace("{FlightDuration}", FormatDuration(segment.duration))
                            .Replace("{FlightNumber}", $"{segment.carrierCode}{segment.number}")
                            .Replace("{AirlineName}", airlineName)
                            .Replace("{CabinClass}", cabinClass)
                            .Replace("{AircraftType}", segment.aircraft?.code ?? "N/A")
                            .Replace("{CheckedBaggage}", checkedBaggage)
                            .Replace("{CarryOnBaggage}", carryOnBaggage)
                            .Replace("{TravelerRows}", $"{travelerRows}"));
                    }
                }
            }

            return sectionsBuilder.ToString();
        }


        /// <summary>
        /// Generates trip sections for multi-city flights
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <param name="tripSectionTemplate"></param>
        /// <returns></returns>
        private async Task<string> GenerateMultiCitySections(FlightOrderCreateQuery flightOrderedData, string tripSectionTemplate)
        {
            StringBuilder sectionsBuilder = new StringBuilder();
            // Step 1: Load dictionaries once
            var airlineDict = _referenceDataService.GetAirlineDictionary();
            var cityDict = _referenceDataService.GetCityDictionary();

            // Sort flight offers by their earliest departure time for chronological order
            var flightOffersWithDates = new List<(FlightOffer offer, DateTime earliestDeparture, int originalIndex)>();

            for (int i = 0; i < flightOrderedData.flightOffers.Count; i++)
            {
                var flightOffer = flightOrderedData.flightOffers[i];
                DateTime earliestDeparture = DateTime.MaxValue;

                // Find the earliest departure time across all segments in this flight offer
                foreach (var itinerary in flightOffer.itineraries)
                {
                    foreach (var segment in itinerary.segments)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(segment.departure?.at))
                            {
                                var departureTime = DateTime.ParseExact(segment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                if (departureTime < earliestDeparture)
                                {
                                    earliestDeparture = departureTime;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to parse departure time for segment: {ex.Message}");
                        }
                    }
                }

                flightOffersWithDates.Add((flightOffer, earliestDeparture, i));
            }

            // Sort flight offers by their earliest departure time
            var sortedFlightOffers = flightOffersWithDates
                .OrderBy(x => x.earliestDeparture)
                .ToList();

            // Process flight offers in chronological order
            for (int i = 0; i < sortedFlightOffers.Count; i++)
            {
                var currentFlightOffer = sortedFlightOffers[i].offer;

                // Sort itineraries by departure time with proper error handling
                var sortedItineraries = currentFlightOffer.itineraries
                    .OrderBy(it => 
                    {
                        try
                        {
                            var firstSegment = it.segments?.FirstOrDefault();
                            if (firstSegment != null && !string.IsNullOrEmpty(firstSegment.departure?.at))
                            {
                                return DateTime.ParseExact(firstSegment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                            }
                            return DateTime.MaxValue;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to parse departure time for itinerary: {ex.Message}");
                            return DateTime.MaxValue;
                        }
                    })
                    .ToList();

                foreach (var itinerary in sortedItineraries)
                {
                    // Sort segments within each itinerary by departure time
                    var sortedSegments = itinerary.segments
                        .OrderBy(seg => 
                        {
                            try
                            {
                                if (!string.IsNullOrEmpty(seg.departure?.at))
                                {
                                    return DateTime.ParseExact(seg.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                }
                                return DateTime.MaxValue;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogWarning($"Failed to parse segment departure time: {ex.Message}");
                                return DateTime.MaxValue;
                            }
                        })
                        .ToList();

                    foreach (var segment in sortedSegments)
                    {
                        //var departureCity = _airLinesMastersRepository.SearchByCityCode(segment.departure.iataCode).FirstOrDefault()?.CityName ?? segment.departure.iataCode;
                        //var arrivalCity = _airLinesMastersRepository.SearchByCityCode(segment.arrival.iataCode).FirstOrDefault()?.CityName ?? segment.arrival.iataCode;
                        //var airlineName = _airLinesMastersRepository.SearchByAirlineCode(segment.carrierCode).FirstOrDefault()?.BusinessName ?? segment.carrierCode;

                        var departureCity = cityDict.TryGetValue(segment.departure.iataCode, out var cityName) ? cityName : "Unknown City";
                        var arrivalCity = cityDict.TryGetValue(segment.arrival.iataCode, out var cityName1) ? cityName : "Unknown City";
                        var airlineName = airlineDict.TryGetValue(segment.carrierCode, out var name) ? name : "Unknown Airline";

                        var departureTime = DateTime.ParseExact(segment.departure.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                        var arrivalTime = DateTime.ParseExact(segment.arrival.at, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

                        var baggageDetails = currentFlightOffer.travelerPricings
                            .SelectMany(x => x.fareDetailsBySegment)
                            .Select(fds => fds.includedCheckedBags)
                            .FirstOrDefault();

                        var checkedBaggage = baggageDetails?.quantity > 0 ? $"{baggageDetails.quantity} piece(s)" : "No checked baggage included";
                        var carryOnBaggage = baggageDetails?.weight > 0 ? $"{baggageDetails.weight} kg" : "No carry-on baggage included";

                        var cabinClass = currentFlightOffer.travelerPricings
                            .SelectMany(x => x.fareDetailsBySegment)
                            .Select(x => x.cabin)
                            .FirstOrDefault() ?? "ECONOMY";

                        // Generate traveler rows with dynamic traveler types from flight offer
                        var travelerRows = GenerateTravelerRowsWithTypes(flightOrderedData.travelers, flightOrderedData.id, currentFlightOffer);

                        sectionsBuilder.Append(tripSectionTemplate
                            .Replace("{TripHeader}", $"Flight Segment: {departureCity} to {arrivalCity}")
                            .Replace("{DepartureCode}", segment.departure.iataCode)
                            .Replace("{DepartureCity}", departureCity)
                            .Replace("{DepartureTime}", departureTime.ToString("hh:mm tt, MMM dd, yyyy", CultureInfo.InvariantCulture))
                            .Replace("{DepartureTerminal}", segment.departure.terminal ?? "TBD")
                            .Replace("{ArrivalCode}", segment.arrival.iataCode)
                            .Replace("{ArrivalCity}", arrivalCity)
                            .Replace("{ArrivalTime}", arrivalTime.ToString("hh:mm tt, MMM dd, yyyy", CultureInfo.InvariantCulture))
                            .Replace("{ArrivalTerminal}", segment.arrival.terminal ?? "TBD")
                            .Replace("{FlightDuration}", FormatDuration(segment.duration))
                            .Replace("{FlightNumber}", $"{segment.carrierCode}{segment.number}")
                            .Replace("{AirlineName}", airlineName)
                            .Replace("{CabinClass}", cabinClass)
                            .Replace("{AircraftType}", segment.aircraft?.code ?? "N/A")
                            .Replace("{CheckedBaggage}", checkedBaggage)
                            .Replace("{CarryOnBaggage}", carryOnBaggage)
                            .Replace("{TravelerRows}", travelerRows));
                    }
                }
            }

            return sectionsBuilder.ToString();
        }

        /// <summary>
        /// Generates HTML rows for travelers table
        /// </summary>
        /// <param name="travelers"></param>
        /// <param name="confirmationCode"></param>
        /// <returns></returns>
        private string GenerateTravelerRows(List<TravelerElement> travelers, string confirmationCode)
        {
            StringBuilder rowsBuilder = new StringBuilder();

            foreach (var traveler in travelers)
            {
                // Since TravelerElement doesn't have travelerType, we'll default to ADULT
                // The actual traveler type is determined by TravelerPricing.travelerType in the flight offers
                var travelerType = "ADULT"; // Default to ADULT since we can't determine from TravelerElement
                var email = traveler.contact?.emailAddress ?? "N/A";
                var phone = traveler.contact?.phones?.FirstOrDefault()?.number ?? "N/A";

                rowsBuilder.AppendLine($@"
                    <tr>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{traveler.name.firstName} {traveler.name.lastName}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{travelerType}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{email}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{phone}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{confirmationCode}</td>
                    </tr>");
            }

            return rowsBuilder.ToString();
        }

        /// <summary>
        /// Generates HTML rows for travelers table with dynamic traveler types from flight offer
        /// </summary>
        /// <param name="travelers"></param>
        /// <param name="confirmationCode"></param>
        /// <param name="flightOffer"></param>
        /// <returns></returns>
        private string GenerateTravelerRowsWithTypes(List<TravelerElement> travelers, string confirmationCode, FlightOffer flightOffer)
        {
            StringBuilder rowsBuilder = new StringBuilder();

            // Create a mapping of traveler index to traveler type from flight offer
            var travelerTypeMapping = new Dictionary<int, string>();
            
            // Extract traveler types from flight offer's travelerPricings
            for (int i = 0; i < flightOffer.travelerPricings.Count; i++)
            {
                var travelerPricing = flightOffer.travelerPricings[i];
                travelerTypeMapping[i] = travelerPricing.travelerType;
            }

            for (int i = 0; i < travelers.Count; i++)
            {
                var traveler = travelers[i];
                
                // Get traveler type from mapping, default to ADULT if not found
                var travelerType = travelerTypeMapping.ContainsKey(i) ? travelerTypeMapping[i] : "ADULT";
                
                // Convert traveler type to display format
                var displayTravelerType = ConvertTravelerTypeToDisplay(travelerType);
                
                var email = traveler.contact?.emailAddress ?? "N/A";
                var phone = traveler.contact?.phones?.FirstOrDefault()?.number ?? "N/A";
               

                rowsBuilder.AppendLine($@"
                    <tr>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{traveler.name.firstName} {traveler.name.lastName}</td>
                         <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{traveler.gender}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{displayTravelerType}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{email}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{phone}</td>
                        <td style='padding: 12px; text-align: left; border: 1px solid #ddd; font-size: 14px;'>{confirmationCode}</td>

                    </tr>");
            }

            return rowsBuilder.ToString();
        }

        /// <summary>
        /// Converts traveler type from API format to display format
        /// </summary>
        /// <param name="travelerType"></param>
        /// <returns></returns>
        private string ConvertTravelerTypeToDisplay(string travelerType)
        {
            return travelerType switch
            {
                "ADULT" => "Adult",
                "CHILD" => "Child",
                "INFANT" => "Infant",
                "HELD_INFANT" => "Infant on laps",
                "SEATED_INFANT" => "Seated Infant",
                "YOUNG_ADULT" => "Young Adult",
                "DISABLED" => "Disabled",
                "DISABLED_CHILD" => "Disabled Child",
                "ESCORT" => "Escort",
                "LARGE_FAMILY" => "Large Family",
                "STATE_RESIDENT" => "State Resident",
                _ => travelerType // Return as-is if unknown
            };
        }

        /// <summary>
        /// Formats duration string from ISO 8601 format to readable format
        /// </summary>
        /// <param name="duration"></param>
        /// <returns></returns>
        private string FormatDuration(string duration)
        {
            if (string.IsNullOrEmpty(duration))
                return "N/A";

            var regex = new System.Text.RegularExpressions.Regex(@"PT(\d+H)?(\d+M)?");
            var match = regex.Match(duration);
            var hours = match.Groups[1].Value.Replace("H", "");
            var minutes = match.Groups[2].Value.Replace("M", "");

            string formattedDuration = "";
            if (!string.IsNullOrEmpty(hours))
            {
                formattedDuration += $"{hours}h ";
            }
            if (!string.IsNullOrEmpty(minutes))
            {
                formattedDuration += $"{minutes}m";
            }

            return formattedDuration.Trim();
        }


        /// <summary>
        /// API for cancel a flight order
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CancelFlightOrderById(string orderId)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();
                var flightOrderCreateQuery = amadeus.booking.flightOrder.deleteFlightOrderManagement(Params
                .with("flight-orderId", orderId));
                if (flightOrderCreateQuery.Any())
                {
                    _logger.LogInformation("Flight Order Cancelled successfully.");
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Flight Order Cancelled  successfully.",
                        Data = flightOrderCreateQuery,
                        StatusCode = 200
                    };
                }
                else
                {
                    _logger.LogInformation(" There is an error encountered in the FlightBookingEngineService while executing the CancelFlightOrderById function.");
                    return new ResponseModel
                    {
                        Status = Status.Warning,
                        Message = "No data found related to this Order ID",
                        Data = null,
                        StatusCode = 404
                    };
                }
            }
            catch (amadeus.exceptions.ResponseException ex)
            {
                if (ex.Message == "[204]")
                {
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        Message = "Flight Order Cancelled  successfully.",
                        Data = null,
                        StatusCode = 204
                    };
                }
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the CancelFlightOrderById function. (Amadeus Exceptions)");
                return new ResponseModel
                {
                    Status = Status.Success,
                    Message = "There is an error encountered in the FlightBookingEngineService while executing the CancelFlightOrderById function. (Amadeus Exceptions)",
                    Data = null,
                    StatusCode = 500,
                    AmadeusMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the CancelFlightOrderById function.");
                return new ResponseModel
                {
                    Status = Status.Success,
                    Message = "Internal Server Error.",
                    Data = null,
                    StatusCode = 500
                };
            }
        }


        /// <summary>
        /// Send the email for the Pnr data 
        /// </summary>
        /// <param name="flightOrderedData"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SendEmailForPnrDetails(object flightOrderedData)
        {
            try
            {
                Amadeus amadeus = Amadeus.builder().build();

                // Serialize and deserialize to proper model
                string jsonString = JsonConvert.SerializeObject(flightOrderedData);
                FlightOrderCreateQuery flightOrderCreate = JsonConvert.DeserializeObject<FlightOrderCreateQuery>(jsonString);

                // Fallback to provided email/contact if null in object
                string contactPnr = flightOrderCreate?.contacts?[0]?.phones?[0]?.number;
                string emailPnr = flightOrderCreate?.contacts?[0]?.emailAddress;

                // Send email confirmation
                var emailStatus = await SendEnhancedEmailConfirmation(flightOrderCreate, emailPnr, contactPnr);

                if(emailStatus)
                {
                    _logger.LogInformation("Succesfully sent the email for the pnr details..");
                }
                return new ResponseModel
                {
                    StatusCode = 200,
                    Message = "Email sent successfully for sending the pnr data",
                    Data = emailStatus
                };
            }
            catch (Exception ex)
            {
                // Log error here if needed
                _logger.LogError(ex, "There is an error encountered in the FlightBookingEngineService while executing the SendEmailForPnrDetails function");
                return new ResponseModel
                {
                    StatusCode = 500,
                    Message = $"Failed to send email: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}



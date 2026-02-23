using Domain.DTO.BookingHistory;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Repository.Interface;

namespace Repository.Implementation
{
    public class SegmentRepository : ISegmentRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<SegmentRepository> _logger;

        public SegmentRepository(FlightDbContext flightDbContext, ILogger<SegmentRepository> logger)
        {
            _flightDbContext = flightDbContext;
            _logger = logger;
        }

        /// <summary>
        /// Insert record into the segment table.
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="flightOfferId"></param>
        /// <param name="fareBasis"></param>
        /// <returns></returns>
        public async Task<bool> Insert(amadeus.resources.Segment segment, Guid flightOfferId, string fareBasis)
        {
            try
            {
                Domain.Model.Segment segmentDb = new()
                {
                    AircraftCode = segment.aircraft.code.IsNullOrEmpty() ? "" : segment.aircraft.code,
                    ArrivalAirportCode = segment.arrival.iataCode.IsNullOrEmpty() ? "" : segment.arrival.iataCode,
                    ArrivalAirportTime = segment.arrival.at.IsNullOrEmpty() ? DateTime.UtcNow : Convert.ToDateTime(segment.arrival.at),
                    BlacklistedInEU = segment.blacklistedInEU,
                    Cabin = segment.co2Emissions.FirstOrDefault().cabin.IsNullOrEmpty() ? "" : segment.co2Emissions.FirstOrDefault().cabin,
                    CarrierCode = segment.carrierCode.IsNullOrEmpty() ? "" : segment.carrierCode,
                    DepartureAirportCode = segment.departure.iataCode.IsNullOrEmpty() ? "" : segment.departure.iataCode,
                    DepartureAirportTime = segment.departure.at.IsNullOrEmpty() ? DateTime.UtcNow : Convert.ToDateTime(segment.departure.at),
                    Duration = segment.duration.IsNullOrEmpty() ? "" : segment.duration,
                    FareBasis = fareBasis,
                    Number = segment.number.IsNullOrEmpty() ? "" : segment.number,
                    NumberOfStops = segment.numberOfStops,
                    OperatingCarrierCode = segment.operating == null ? "" : segment.operating.carrierCode.IsNullOrEmpty() ? "" : segment.operating.carrierCode,

                    FlightOfferId = flightOfferId,
                    Id = new Guid(),
                };

                await _flightDbContext.Segments.AddAsync(segmentDb);
                await _flightDbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the SegmentRepository while executing Insert function.");

                return false;
            }
        }

        /// <summary>
        /// Getting the booking history details grouped by flight order
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<BookingHistoryDTO>> GetFlightBookingDetailsByUserId(Guid userId)
        {
            try
            {
                // First, get the flight orders with payment information (distinct to avoid duplicates from multiple travelers)
                var flightOrders = await (from user in _flightDbContext.Users
                                          join mapper in _flightDbContext.TravelerFlightOrderMappers on user.Id equals mapper.UserId
                                          join payment in _flightDbContext.PaymentTransactions on mapper.FlightOrderId equals payment.FlightOrderId
                                          join flightorder in _flightDbContext.FlightOrders on mapper.FlightOrderId equals flightorder.Id
                                          where user.Id == userId
                                          select new   
                                          {
                                              user.Id,
                                              user.FirstName,
                                              user.LastName,
                                              payment.AmountReceived,
                                              TransactionID = payment.Id,
                                              flightorder.AmadeusOrderId,
                                              FlightOrderId = flightorder.Id,
                                              AmadeusReferences = flightorder.AmadeusReference,
                                              payment.BookingStatus
                                          })
                                          .GroupBy(x => x.FlightOrderId) // Group by FlightOrderId to get distinct orders
                                          .Select(g => g.First()) // Take the first record from each group
                                          .ToListAsync();

                // Get traveler information for each flight order from TravelerFlightOrderMappers
                var flightOrderIds = flightOrders.Select(fo => fo.FlightOrderId).ToList();
                var travelerMappings = await (from mapper in _flightDbContext.TravelerFlightOrderMappers
                                             join traveler in _flightDbContext.Travelers on mapper.TravelerId equals traveler.Id
                                             where flightOrderIds.Contains(mapper.FlightOrderId) && mapper.UserId == userId
                                             select new
                                             {
                                                 FlightOrderIds = mapper.FlightOrderId,
                                                 Traveler = new TravelerDTO
                                                 {
                                                     TravelerId = traveler.Id,
                                                     FirstName = traveler.FirstName,
                                                     LastName = traveler.LastName
                                                 }
                                             }).ToListAsync();

                // Group travelers by flight order
                var travelersByFlightOrder = travelerMappings
                    .GroupBy(tm => tm.FlightOrderIds)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.Traveler).ToList());


                // Get all segments for all flight orders in one query
                var allSegments = await (from flightOffer in _flightDbContext.FlightOffers
                                        join segment in _flightDbContext.Segments on flightOffer.Id equals segment.FlightOfferId
                                        where flightOrderIds.Contains(flightOffer.FlightOrderId)
                                        orderby segment.DepartureAirportTime
                                        select new
                                        {
                                            FlightOrderIds = flightOffer.FlightOrderId,
                                            segment.DepartureAirportCode,
                                            segment.ArrivalAirportCode,
                                            segment.DepartureAirportTime,
                                            segment.ArrivalAirportTime,
                                            segment.Cabin,
                                            segment.NumberOfStops,
                                            segment.Duration
                                        }).ToListAsync();

                // Get all unique airport codes for city lookups
                var airportCodes = allSegments
                    .SelectMany(s => new[] { s.DepartureAirportCode, s.ArrivalAirportCode })
                    .Distinct()
                    .ToList();

                var cityMasters = await _flightDbContext.CityMasters
                    .Where(c => airportCodes.Contains(c.IAtaCode))
                    .Select(c => new { c.IAtaCode, c.CityName, c.Name })
                    .ToListAsync();

                var cityLookup = cityMasters.ToDictionary(c => c.IAtaCode, c => new { c.CityName, c.Name });

                var bookingHistory = flightOrders.Select(fo =>
                {
                    // Get segments for this specific flight order
                    var segments = allSegments.Where(s => s.FlightOrderIds == fo.FlightOrderId).ToList();

                    if (!segments.Any())
                        return null;

                    // First & last segments
                    var firstSegment = segments.First();
                    var lastSegment = segments.Last();

                    // Departure info using lookup
                    var departureInfo = cityLookup.GetValueOrDefault(firstSegment.DepartureAirportCode);
                    var departureCity = departureInfo?.CityName;
                    var departureAirportName = departureInfo?.Name;

                    // Arrival info using lookup
                    var arrivalInfo = cityLookup.GetValueOrDefault(lastSegment.ArrivalAirportCode);
                    var arrivalCity = arrivalInfo?.CityName;
                    var arrivalAirportName = arrivalInfo?.Name;

                    // Layovers
                    var hasLayovers = segments.Count > 1;
                    var layoverInfo = "";

                    if (hasLayovers)
                    {
                        var layoverSegments = segments.Take(segments.Count - 1).ToList();
                        var layoverDetails = new List<string>();

                        foreach (var layover in layoverSegments)
                        {
                            var layoverInfo_lookup = cityLookup.GetValueOrDefault(layover.ArrivalAirportCode);
                            var layoverCity = layoverInfo_lookup?.CityName;

                            if (!string.IsNullOrEmpty(layoverCity))
                            {
                                layoverDetails.Add(layoverCity);
                            }
                        }

                        if (layoverDetails.Any())
                        {
                            layoverInfo = $"Via: {string.Join(", ", layoverDetails)}";
                        }
                    }

                    // Get travelers for this specific flight order
                    var travelersForThisOrder = travelersByFlightOrder.GetValueOrDefault(fo.FlightOrderId, new List<TravelerDTO>());

                    return new BookingHistoryDTO
                    {
                        TransactionID = fo.TransactionID,
                        FirstName = fo.FirstName,
                        LastName = fo.LastName,
                        Amount = fo.AmountReceived,
                        AssociatedTravelers = travelersForThisOrder, // ✅ travelers specific to this flight order
                        DepartureAirportCode = firstSegment.DepartureAirportCode,
                        ArrivalAirportCode = lastSegment.ArrivalAirportCode,
                        DepartureCity = departureCity,
                        DepartureAirportName = departureAirportName,
                        ArrivalCity = arrivalCity,
                        ArrivalAirportName = arrivalAirportName,
                        DepartureDateTime = firstSegment.DepartureAirportTime,
                        ArrivalDateTime = lastSegment.ArrivalAirportTime,
                        CabinType = firstSegment.Cabin,
                        FlightOrderId = fo.AmadeusOrderId,
                        AmadeusReference = fo.AmadeusReferences,
                        LayoverInfo = layoverInfo,
                        TotalSegments = segments.Count(),
                        HasLayovers = hasLayovers
                    };
                }).Where(bh => bh != null);

                // Only return results if primary user
                var isPrimary = await _flightDbContext.Users.AnyAsync(x => x.Id == userId);

                return isPrimary ? bookingHistory : null;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the SegmentRepository while executing GetFlightDetailsByUserId function.");
                return null;
            }
        }
    }
}




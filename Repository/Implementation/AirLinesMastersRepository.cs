using amadeus.resources;
using Domain.DTO.AirLines;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repository.Interface;

namespace Repository.Implementation
{
    public class AirLinesMastersRepository : IAirLinesMastersRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<AirLinesMastersRepository> _logger;

        public AirLinesMastersRepository(FlightDbContext flightDbContext, ILogger<AirLinesMastersRepository> logger)
        {
            _flightDbContext = flightDbContext;
            _logger = logger;
        }

        /// <summary>
        /// Retrieve airline details using the airline code.
        /// </summary>
        /// <param name="airLineCode"></param>
        /// <returns></returns>
        public List<AirLinesDTO> SearchByAirlineCode(string airLineCode)
        {
            try
            {
                var airLines = _flightDbContext.AirLinesMasters
                    .Where(a => a.IAtaCode == airLineCode)
                    .Select(a => new AirLinesDTO
                    {
                        Type = a.Type,
                        IataCode = a.IAtaCode,
                        IcaoCode = a.ICaoCode,
                        BusinessName = a.BusinessName,
                        CommonName = a.Name
                    }).ToList();

                return airLines;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirLinesMastersRepository while executing SearchByAirlineCode function.");
                return null;
            }
        }

        /// <summary>
        /// Insert airline details using the airline code.
        /// </summary>
        /// <param name="airline"></param>
        public void InsertAirlineDetails(Airline[] airlines)
        {
            try
            {
                if (airlines != null && airlines.Any())
                {

                    foreach (var airline in airlines)
                    {
                        // Check if the airline with the same IATA code already exists in the database
                        bool exists = _flightDbContext.AirLinesMasters.Any(x => x.IAtaCode == airline.iataCode);

                        if (!exists)
                        {
                            // If the airline with the same IATA code doesn't exist, insert it into the database
                            var airLinesMaster = new AirLinesMaster
                            {
                                Type = airline.type,
                                IAtaCode = airline.iataCode,
                                ICaoCode = airline.icaoCode,
                                BusinessName = airline.businessName,
                                Name = airline.commonName
                            };

                            _flightDbContext.Add(airLinesMaster);
                        }
                    }

                    _flightDbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirLinesMastersRepository while executing InsertAirlineDetails function.");
            }
        }

        /// <summary>
        /// Insert City details using the City code.
        /// </summary>
        /// <param name="locations"></param>
        public void InsertCityDetails(Location[] locations)
        {
            try
            {
                if (locations != null && locations.Any())
                {

                    foreach (var city in locations)
                    {
                        // Check if the airline with the same IATA code already exists in the database
                        bool exists = _flightDbContext.CityMasters.Any(x => x.IAtaCode == city.iataCode);

                        if (!exists)
                        {
                            // If the airline with the same IATA code doesn't exist, insert it into the database
                            var cityMaster = new CityMaster
                            {
                                Type = city.type,
                                IAtaCode = city.iataCode,
                                RegionCode = city.address.regionCode,
                                CountryCode = city.address.countryCode,
                                CityCode = city.address.cityCode,
                                CityName = city.address.cityName,
                                CountryName = city.address.countryName,
                                DetailedName = city.detailedName,
                                Name =city.name,
                            };

                            _flightDbContext.Add(cityMaster);
                        }
                    }

                    _flightDbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirLinesMastersRepository while executing InsertCityDetails function.");
            }
        }

        /// <summary>
        /// search by city code
        /// </summary>
        /// <param name="cityCode"></param>
        /// <returns></returns>
        public List<CityDTO> SearchByCityCode(string cityCode)
        {
            try
            {
                var airLines = _flightDbContext.CityMasters
                    .Where(a => a.IAtaCode == cityCode)
                    .Select(a => new CityDTO
                    {
                        Type = a.Type,
                        IAtaCode = a.IAtaCode,
                        Name = a.Name,
                        RegionCode = a.RegionCode,
                        CountryCode = a.CountryCode,
                        CityCode= a.CityCode,
                        CityName = a.CityName,
                        DetailedName = a.DetailedName,
                        CountryName=a.CountryName
                        
                    }).ToList();

                return airLines;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AirLinesMastersRepository while executing SearchByAirlineCode function.");
                return null;
            }
        }

        public IEnumerable<AirLinesMaster> GetAll()
        {
            // EF Core query to get all airline rows
            return _flightDbContext.AirLinesMasters
                           .AsNoTracking()  // improves performance for read-only queries
                           .ToList();
        }


    }
}

using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Repository.Interface;


namespace Repository.Implementation
{
    public class CityMasterRepository : ICityMasterRepository
    {
        private readonly FlightDbContext _flightDbContext;
        public CityMasterRepository(FlightDbContext flightDbContext)
        {

            _flightDbContext = flightDbContext;
        }


        /// <summary>
        /// get all data at once from citymasters
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CityMaster> GetAllCities()
        {
            // EF Core query to get all city rows
            return _flightDbContext.CityMasters
                           .AsNoTracking() // improves performance for read-only queries
                           .ToList();
        }
    }
}

using Microsoft.Extensions.Caching.Memory;
using Repository.Interface;
using Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class ReferenceDataService : IReferenceDataService
    {
        private readonly IAirLinesMastersRepository _airlinesRepo;
        private readonly ICityMasterRepository _cityRepo;
        private readonly IMemoryCache _cache;

        private const string AirlinesCacheKey = "AirlinesCache";
        private const string CitiesCacheKey = "CitiesCache";

        public ReferenceDataService(
            IAirLinesMastersRepository airlinesRepo,
            ICityMasterRepository cityRepo,
            IMemoryCache cache)
        {
            _airlinesRepo = airlinesRepo;
            _cityRepo = cityRepo;
            _cache = cache;
        }

        public Dictionary<string, string> GetAirlineDictionary()
        {
            return _cache.GetOrCreate(AirlinesCacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return _airlinesRepo.GetAll()
                                    .ToDictionary(a => a.IAtaCode, a => a.Name);
            });
        }

        public Dictionary<string, string> GetCityDictionary()
        {
            return _cache.GetOrCreate(CitiesCacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return _cityRepo.GetAllCities()
                                .ToDictionary(c => c.IAtaCode, c => c.CityName);
            });
        }
    }
  }


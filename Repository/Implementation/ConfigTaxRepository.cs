using Domain.DTO.Taxes;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repository.Interface;

namespace Repository.Implementation
{

    public class ConfigTaxRepository : IConfigTaxRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<ConfigTaxRepository> _logger;
        public ConfigTaxRepository(FlightDbContext flightDbContext, ILogger<ConfigTaxRepository> logger)
        {
            _flightDbContext = flightDbContext;
            _logger = logger;
        }

        /// <summary>
        /// Get all the Configtaxes
        /// data 
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ConfigTax>> GetAllAsync()
        {
            return await _flightDbContext.ConfigTaxes.ToListAsync();
        }
        /// <summary>
        /// Get the details of the
        /// configtax by the id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        public async Task<ConfigTax> GetByIdAsync(Guid id)
        {
            return await _flightDbContext.ConfigTaxes.FindAsync(id);
        }

        /// <summary>
        /// Add the new details
        /// of the configtax
        /// </summary>
        /// <param name="configTaxDto"></param>
        /// <returns></returns>
        public async Task<ConfigTax> AddAsync(ConfigTaxDTO configTaxDto)
        {

            bool exists = await _flightDbContext.ConfigTaxes.AnyAsync(ct => ct.ConfigName == configTaxDto.ConfigName);

            if (exists)
            {
                return null;
            }
            var configTax = new ConfigTax
            {
                ConfigValue = configTaxDto.ConfigValue,
                ConfigName = configTaxDto.ConfigName
            };

            _flightDbContext.ConfigTaxes.Add(configTax);
            await _flightDbContext.SaveChangesAsync();
            return configTax;
        }
        /// <summary>
        /// Update the details
        /// by the given id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="configTaxDto"></param>
        /// <returns></returns>
        public async Task<ConfigTax> UpdateAsync(Guid id, ConfigTaxDTO configTaxDto)
        {
            var configTax = await _flightDbContext.ConfigTaxes.FindAsync(id);
            if (configTax == null) return null;

            configTax.ConfigValue = configTaxDto.ConfigValue;
            configTax.ConfigName = configTaxDto.ConfigName;
            configTax.UpdatedAt = DateTime.UtcNow;

            _flightDbContext.ConfigTaxes.Update(configTax);
            await _flightDbContext.SaveChangesAsync();
            return configTax;
        }
        /// <summary>
        /// Delete the details
        /// by the given id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var configTax = await _flightDbContext.ConfigTaxes.FindAsync(id);
            if (configTax == null) return false;

            _flightDbContext.ConfigTaxes.Remove(configTax);
            await _flightDbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// calculate tax present in table for given amount 
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public async Task<(List<CalculateResponse> taxes, decimal totalAmount)> CalculateTaxForAmount(decimal amount)
        {
            if (amount <= 0)
            {
                // You might want to handle this case differently
                return (null, 0);
            }

            var allConfigs = await _flightDbContext.ConfigTaxes.ToListAsync();
            if (allConfigs == null || allConfigs.Count == 0)
            {
                // You might want to handle this case differently
                return (null, 0);
            }

            var response = new List<CalculateResponse>();

            foreach (var config in allConfigs)
            {
                decimal percentageAmount = Math.Round(amount * (config.ConfigValue / 100), 2);

                response.Add(new CalculateResponse
                {
                    ConfigName = config.ConfigName,
                    PercentageAmount = percentageAmount
                });
            }

            decimal totalPercentageAmount = Math.Round(allConfigs.Sum(ct => amount * (ct.ConfigValue / 100)), 2);
            decimal calculateResponse = Math.Round(totalPercentageAmount + amount, 2);

            return (response, calculateResponse);
        }
    }
    }

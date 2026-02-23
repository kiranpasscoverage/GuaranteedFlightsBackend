using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Repository.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository.Implementation
{
    public class AppConfigurationRepository : IAppConfigurationRepository
    {
        private readonly FlightDbContext _context;
        
        public AppConfigurationRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AppConfiguration>> GetAllAsync()
        {
            return await _context.AppConfigurations.ToListAsync();
        }

        public async Task<AppConfiguration> GetByIdAsync(Guid id)
        {
            return await _context.AppConfigurations.FindAsync(id);
        }

        public async Task<AppConfiguration> AddAsync(AppConfiguration entity)
        {
            entity.Id = Guid.NewGuid();
            _context.AppConfigurations.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<AppConfiguration> UpdateAsync(AppConfiguration entity)
        {
            var existingEntity = await _context.AppConfigurations.FindAsync(entity.Id);
            if (existingEntity == null)
                return null;

            existingEntity.Section = entity.Section;
            existingEntity.Key = entity.Key;
            existingEntity.Value = entity.Value;
            existingEntity.IsActive = entity.IsActive;

            await _context.SaveChangesAsync();
            return existingEntity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.AppConfigurations.FindAsync(id);
            if (entity == null)
                return false;

            _context.AppConfigurations.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AppConfiguration>> GetBySectionAsync(string section)
        {
            return await _context.AppConfigurations
                .Where(x => x.Section == section && x.IsActive)
                .ToListAsync();
        }

        public async Task<AppConfiguration> GetByKeyAsync(string key)
        {
            return await _context.AppConfigurations
                .FirstOrDefaultAsync(x => x.Key == key && x.IsActive);
        }
    }
} 
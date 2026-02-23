using Domain.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository.Interface
{
    public interface IAppConfigurationRepository
    {
        Task<IEnumerable<AppConfiguration>> GetAllAsync();
        Task<AppConfiguration> GetByIdAsync(Guid id);
        Task<AppConfiguration> AddAsync(AppConfiguration entity);
        Task<AppConfiguration> UpdateAsync(AppConfiguration entity);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<AppConfiguration>> GetBySectionAsync(string section);
        Task<AppConfiguration> GetByKeyAsync(string key);
    }
} 
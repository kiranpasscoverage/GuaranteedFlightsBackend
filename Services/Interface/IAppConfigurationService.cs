using Domain.DTO.Settings;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IAppConfigurationService
    {
        Task<IEnumerable<AppConfigurationDTO>> GetAllAsync();
        Task<AppConfigurationDTO> GetByIdAsync(Guid id);
        Task<AppConfigurationDTO> AddAsync(AppConfigurationDTO dto);
        Task<AppConfigurationDTO> UpdateAsync(Guid id, AppConfigurationDTO dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<AppConfigurationDTO>> GetBySectionAsync(string section);
        Task<AppConfigurationDTO> GetByKeyAsync(string key);
    }
} 
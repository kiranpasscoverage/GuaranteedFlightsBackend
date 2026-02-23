using Domain.DTO.Settings;
using Domain.Model;
using Repository.Interface;
using Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class AppConfigurationService : IAppConfigurationService
    {
        private readonly IAppConfigurationRepository _repository;

        public AppConfigurationService(IAppConfigurationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AppConfigurationDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(MapToDTO);
        }

        public async Task<AppConfigurationDTO> GetByIdAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity != null ? MapToDTO(entity) : null;
        }

        public async Task<AppConfigurationDTO> AddAsync(AppConfigurationDTO dto)
        {
            var entity = MapToEntity(dto);
            var result = await _repository.AddAsync(entity);
            return MapToDTO(result);
        }

        public async Task<AppConfigurationDTO> UpdateAsync(Guid id, AppConfigurationDTO dto)
        {
            var entity = MapToEntity(dto);
            entity.Id = id;
            var result = await _repository.UpdateAsync(entity);
            return result != null ? MapToDTO(result) : null;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<AppConfigurationDTO>> GetBySectionAsync(string section)
        {
            var entities = await _repository.GetBySectionAsync(section);
            return entities.Select(MapToDTO);
        }

        public async Task<AppConfigurationDTO> GetByKeyAsync(string key)
        {
            var entity = await _repository.GetByKeyAsync(key);
            return entity != null ? MapToDTO(entity) : null;
        }

        private AppConfigurationDTO MapToDTO(AppConfiguration entity)
        {
            return new AppConfigurationDTO
            {
                Id = entity.Id,
                Section = entity.Section,
                Key = entity.Key,
                Value = entity.Value,
                IsActive = entity.IsActive
            };
        }

        private AppConfiguration MapToEntity(AppConfigurationDTO dto)
        {
            return new AppConfiguration
            {
                Id = dto.Id,
                Section = dto.Section,
                Key = dto.Key,
                Value = dto.Value,
                IsActive = dto.IsActive
            };
        }
    }
} 
using System;

namespace Domain.DTO.Settings
{
    public class AppConfigurationDTO
    {
        public Guid Id { get; set; }
        public string Section { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsActive { get; set; }
    }
} 
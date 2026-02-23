using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store City details.
    /// </summary>
    public class CityMaster
    {
        public CityMaster()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string Type { get; set; }
        public string? IAtaCode { get; set; }
        public string? Name { get; set; }
        public string RegionCode { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string DetailedName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}

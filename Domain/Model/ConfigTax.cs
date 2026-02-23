using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// This table will contain tax on final flight order pricing.
    /// </summary>
    public class ConfigTax
    {
        public ConfigTax()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public decimal ConfigValue { get; set; }
        public string ConfigName{ get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

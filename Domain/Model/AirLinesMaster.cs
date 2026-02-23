using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store Airline details.
    /// </summary>
    public class AirLinesMaster
    {
        public AirLinesMaster()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string Type { get; set; }
        public string? IAtaCode { get; set; }
        public string? ICaoCode { get; set; }
        public string? BusinessName { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    /// <summary>
    /// Table to store passenger document details.
    /// </summary>
    public class Document
    {
        public Document()
        {
            Id = Guid.NewGuid();
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public Guid Id { get; set; }
        public string DocNumber { get; set; }
        public string DocType { get; set; }
        public Guid UserId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string IssuanceCountry { get; set; }
        public string IssuanceLocation { get; set; }
        public string Nationality { get; set; }
        public string BirthPlace { get; set; }
        public bool Holder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

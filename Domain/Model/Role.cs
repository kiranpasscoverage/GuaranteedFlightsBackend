using Microsoft.AspNetCore.Identity;

namespace Domain.Model
{
    /// <summary>
    /// Table containing the roles of the users.
    /// </summary>
    public class Role : IdentityRole<Guid>
    {
        public Role()
        {
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}

using Microsoft.AspNetCore.Identity;

namespace NotesBFF.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
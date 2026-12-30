
using System.ComponentModel.DataAnnotations;

namespace UserTaskApi.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Username { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        // Rola użytkownika: User lub Admin
        public string Role { get; set; } = "User";

        // Relacja z TaskItem
        public List<TaskItem> Tasks { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

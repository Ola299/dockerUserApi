using System.ComponentModel.DataAnnotations;

namespace UserTaskApi.Models
{
    public class UserDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Username { get; set; } = null!;

        public string FirstName { get; set; } = null!;  
        public string LastName { get; set; } = null!;    

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        

        
    }
}

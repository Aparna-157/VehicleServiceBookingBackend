using System.ComponentModel.DataAnnotations;

namespace UserService.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required] public string Name { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Phone { get; set; }
        public string Address { get; set; }
        [Required] public string PasswordHash { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Role { get; set; } // "User" or "Admin"
    }
}
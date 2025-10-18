using System.ComponentModel.DataAnnotations;

namespace StudentRegistrationApp.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";
    }
}

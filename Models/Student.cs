using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentRegistrationApp.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        // Auto generated StudentId like "STD20250001"
        [Required, MaxLength(20)]
        public string StudentId { get; set; } = "";

        [Required, MaxLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = "";

        [MaxLength(50)]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Range(1, 150)]
        public int Age { get; set; }

        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required]
        public string Gender { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, Phone]
        public string Phone { get; set; } = "";

        // Login credentials (username,password) for student login if needed:
        [MaxLength(50)]
        public string? Username { get; set; }

        public string? PasswordHash { get; set; }

        public ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentRegistrationApp.Models
{
    public class Qualification
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Course { get; set; } = "";

        [MaxLength(100)]
        public string? University { get; set; }

        [Range(1900, 2100)]
        public int Year { get; set; }

        [Range(0, 100)]
        public decimal Percentage { get; set; }

        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }
        public Student? Student { get; set; }
    }
}

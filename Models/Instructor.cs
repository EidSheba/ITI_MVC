// Instructor.cs
using System.ComponentModel.DataAnnotations;

namespace ThirdTask.Models
{
    public class Instructor
    {
        // Primary key 
        [Key]
        public Guid Id { get; set; }

        // Instructor full name
        [Required(ErrorMessage = "Instructor name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        // Instructor email address
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        // phone number
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string? PhoneNumber { get; set; }

       
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}

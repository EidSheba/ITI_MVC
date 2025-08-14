// Course.cs
using System.ComponentModel.DataAnnotations;

namespace ThirdTask.Models
{
    public class Course
    {
        // Primary key (GUID)
        [Key]
        public Guid Id { get; set; }

        // Course name - required and limited to 100 characters
        [Required(ErrorMessage = "Course name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        // Course description - required and limited to 500 characters
        [Required(ErrorMessage = "Course description is required")]
        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        // Category can be string or enum (here it's string)
        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; }

        // Start date of the course
        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        // End date of the course
        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        // Status to indicate if course is active
        public bool IsActive { get; set; }
    }
}

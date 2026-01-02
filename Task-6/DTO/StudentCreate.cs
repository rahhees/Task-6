using System.ComponentModel.DataAnnotations;

namespace Task_6.DTO
{
    public class StudentCreate
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Range(15, 100, ErrorMessage = "Age must be between 15 and 100")]
        public int Age { get; set; }

        public DateTime Dob { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}

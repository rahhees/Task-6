using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task_6.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime Dob { get; set; }

        [EmailAddress]
        public string Email { get; set; }
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; } // We will hide this in GET requests

        // Foreign Key Relation
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }
    }
}

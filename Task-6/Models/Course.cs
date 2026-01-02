using System.Text.Json.Serialization;

namespace Task_6.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Teacher { get; set; }

        // Navigation Property: One Course has many Students
        [JsonIgnore] // Prevents "Cycles" in JSON
        public virtual ICollection<Student> Students { get; set; }
    }
}

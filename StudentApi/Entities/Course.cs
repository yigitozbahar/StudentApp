using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using StudentApi.Data;
namespace StudentApi.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string TeacherId { get; set; }
        public virtual ApplicationUser Teacher { get; set; }
        public virtual ICollection<CourseStudent> CourseStudents { get; set; }
    }
} 
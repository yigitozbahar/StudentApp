using System.ComponentModel.DataAnnotations;
namespace StudentUI.Models
{
    public class Courses
    {
        [Key]
        public int CourseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public int TeacherId { get; set; }
    }
} 
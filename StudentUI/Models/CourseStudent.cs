using System.ComponentModel.DataAnnotations;


namespace StudentUI.Models
{
    public class CourseStudent
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int StudentId { get; set; } 
        public Course Course { get; set; }
        public Student Student { get; set; }
    }

}

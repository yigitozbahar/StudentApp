using System.ComponentModel.DataAnnotations;


namespace StudentUI.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserAccountId { get; set; }
        public UserAccount UserAccount { get; set; }
        public ICollection<CourseStudent> CourseStudents { get; set; }

    }
}
using System.ComponentModel.DataAnnotations;


namespace StudentUI.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int UserAccountId { get; set; }

        public UserAccount UserAccount { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
using StudentApi.Data;

namespace StudentApi.Entities
{
    public class CourseStudent
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string StudentId { get; set; }
        public virtual Course Course { get; set; }
        public virtual ApplicationUser Student { get; set; }
    }
}

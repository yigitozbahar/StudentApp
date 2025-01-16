using StudentUI.Models;

namespace StudentUI.Service.Abstract
{
    public interface ICourseService
    {
        Task<List<CourseDTO>> GetAllCoursesAsync();
        Task<CourseDetailsDTO> GetCourseDetails(int courseId);
        Task<List<StudentForCourseDetailDTO>> GetStudentForCourseDetail(int courseId);
    }
}

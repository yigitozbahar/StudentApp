using StudentApi.Models;

namespace StudentApi.Service.Abstract
{
    public interface ICourseService
    {
        Task<IEnumerable<object>> GetAllCoursesAsync();
        Task<CourseDetailsDTO> GetCourseDetailsAsync(int courseId);
        Task<IEnumerable<object>> GetCourseStudentsAsync(int courseId);
    }
}

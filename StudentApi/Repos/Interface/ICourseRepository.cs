using System.Collections;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Repos.Interface
{
    public interface ICourseRepository : IRepository<IdentityContext>
    {
        Task<IEnumerable<object>> GetAllCoursesAsync();
        Task<CourseDetailsDTO> GetCourseDetailsAsync(int courseId);
        Task<IEnumerable<object>> GetCourseStudentsAsync(int courseId);

    }
}

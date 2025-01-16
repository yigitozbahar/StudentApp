using StudentApi.Entities;
using StudentApi.Models;

namespace StudentApi.Service.Abstract
{
    public interface ITeacherService
    {
        Task<Course> AddCourseAsync(CourseDTO course);
        Task DeleteCourseAsync(int Id);
        Task<IEnumerable<object>> GetCreatedCoursesAsync(string Id);
    }
}

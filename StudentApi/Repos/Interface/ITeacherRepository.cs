using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete.Base;

namespace StudentApi.Repos.Interface
{
    public interface ITeacherRepository : IRepository<IdentityContext>
    {
        Task<Course> AddCourseAsync(CourseDTO course);
        Task DeleteCourseAsync(int Id);
        Task<IEnumerable<object>> GetCreatedCoursesAsync(string Id);

    }
}

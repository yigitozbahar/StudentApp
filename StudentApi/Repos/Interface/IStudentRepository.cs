using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Models;


namespace StudentApi.Repos.Interface
{
    public interface IStudentRepository : IRepository<IdentityContext>
    {
        Task AddStudentToCourseAsync(int courseId, string studentId);
        Task<bool> IsInCourseAsync(int courseId, string Id);
        Task RemoveStudentFromCourseAsync(int courseId, string studentId);
        Task<IEnumerable<object>> GetJoinedCoursesAsync(string Id);

        //Task<BasePagingResponse<List<Student>>> GetStudentsPageAsync(int skip, int take);
    }
}
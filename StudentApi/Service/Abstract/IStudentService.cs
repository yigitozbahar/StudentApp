using StudentApi.Entities;
using StudentApi.Models;

namespace StudentApi.Service.Abstract
{
    public interface IStudentService
    {
        Task AddStudentToCourseAsync(int courseId, string studentId);
        Task<bool> IsInCourseAsync(int courseId, string Id);
        Task RemoveStudentFromCourseAsync(int courseId, string studentId);
        Task<IEnumerable<object>> GetJoinedCoursesAsync(string Id);

        //Task<Student?> GetStudentByIdAsync(int Id);
        //Task AddBulkAsync(List<Student> students);
        //Task UpdateStudentAsync(Student student);
        //Task<IEnumerable<Student>> GetAllStudentsAsync();
        //Task AddStudentAsync(Student student);
        //Task DeleteStudentAsync(int studentId);
        //Task<BasePagingResponse<List<Student>>> GetPagedStudentsAsync(int startIndex, int count);
        //Task DeleteBulkAsync(List<int> studentIds);
    }
}

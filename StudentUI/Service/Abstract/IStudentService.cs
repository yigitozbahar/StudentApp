using StudentUI.Models;

namespace StudentUI.Service.Abstract
{
    public interface IStudentService
    {
        Task<object> JoinCourseAsync(int courseId);
        Task<object> LeaveCourseAsync(int courseId);
        Task GetMyCoursesAsync(int Id);
        Task<bool> IsInCourseAsync(int courseId);
    }
}

using Microsoft.AspNetCore.Components.Forms;
using StudentUI.Models;

namespace StudentUI.Service.Abstract
{
    public interface ITeacherService
    {
        Task AddCourse();
        Task DeleteCourse();
        Task<List<CourseDTO>> MyCreatedCourses(string Id);
    }
}

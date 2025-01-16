using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete;
using StudentApi.Repos.Interface;
using StudentApi.Service.Abstract;

namespace StudentApi.Service.Concrete
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        public TeacherService(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }
        public async Task<Course> AddCourseAsync(CourseDTO course)
        {
            return await _teacherRepository.AddCourseAsync(course);
        }

        public async Task DeleteCourseAsync(int Id)
        {
            await _teacherRepository.DeleteCourseAsync(Id);
        }

        public async Task<IEnumerable<object>> GetCreatedCoursesAsync(string Id)
        {
            return await _teacherRepository.GetCreatedCoursesAsync(Id);
        }
    }
}

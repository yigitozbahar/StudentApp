using StudentApi.Models;
using StudentApi.Repos.Concrete;
using StudentApi.Repos.Interface;
using StudentApi.Service.Abstract;

namespace StudentApi.Service.Concrete
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<IEnumerable<object>> GetAllCoursesAsync()
        {
            return await _courseRepository.GetAllCoursesAsync();
        }

        public async Task<CourseDetailsDTO> GetCourseDetailsAsync(int courseId)
        {
            return await _courseRepository.GetCourseDetailsAsync(courseId);
        }

        public async Task<IEnumerable<object>> GetCourseStudentsAsync(int courseId)
        {
            return await _courseRepository.GetCourseStudentsAsync(courseId);
        }
    }
}

using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Service.Abstract;

namespace StudentApi.Controllers
{
    [Authorize]
    [Route("api/course")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> CourseList()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("details/{Id}")]
        public async Task<IActionResult> GetCourseDetails(int Id)
        {
            var course = await _courseService.GetCourseDetailsAsync(Id);

            if (course == null)
            {
                return NotFound(new { Message = "Kurs Bulunamadı." });
            }

            return Ok(course);
        }

        [HttpGet("courseStudents/{Id}")]
        public async Task<IActionResult> GetCourseStudents(int Id)
        {
            var list = await _courseService.GetCourseStudentsAsync(Id);

            return Ok(list);
        }
    }
}

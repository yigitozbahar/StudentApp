using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Service.Abstract;

namespace StudentApi.Controllers
{

    [Authorize(Roles ="Admin,Teacher")]
    [Route("api/teacher")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpPost("addCourse")]
        public async Task<IActionResult> AddCourse(CourseDTO courseDto)
        {
            if (courseDto == null)
            {
                return BadRequest("Kurs verisi sağlanmadı.");
            }

            var createdCourse = await _teacherService.AddCourseAsync(courseDto);

            if (createdCourse == null)
            {
                return BadRequest();
            }
            return Ok(courseDto);
        }

        [HttpDelete("deleteCourse")]
        public async Task<IActionResult> DeleteCourse(int Id)
        {
            await _teacherService.DeleteCourseAsync(Id);
            return NoContent();
        }

        [HttpGet("getMyCourses")]
        public async Task<IActionResult> GetTeachersCourses(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return NotFound();
            }

            var courses = await _teacherService.GetCreatedCoursesAsync(Id);
            return Ok(courses);
        }
    }
}

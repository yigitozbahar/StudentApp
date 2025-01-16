using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Service.Abstract;
using System.Threading.Tasks;

namespace StudentApi.Controllers
{
    [Authorize(Roles = "Student,Admin")]
    [Route("api/students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost("joinCourse")]
        public async Task<IActionResult> JoinCourse(JoinCourse model)
        {
            if (string.IsNullOrEmpty(model.studentId))
            {
                return BadRequest();
            }

            await _studentService.AddStudentToCourseAsync(model.courseId, model.studentId);
            return NoContent();
        }

        [HttpDelete("leaveCourse")]
        public async Task<IActionResult> LeaveCourse(int courseId, string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return BadRequest();
            }

            await _studentService.RemoveStudentFromCourseAsync(courseId, Id);
            return NoContent();
        }

        [HttpGet("isInCourse")]
        public async Task<ActionResult<bool>> IsInCourse(int courseId, string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return BadRequest();
            }

            bool success = await _studentService.IsInCourseAsync(courseId, Id);

            return success;
        }

        [HttpGet("getMyCourses")]
        public async Task<IActionResult> GetJoinedCourses(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return NotFound();
            }

            var courses = await _studentService.GetJoinedCoursesAsync(Id);
            return Ok(courses);
        }
    }
} 
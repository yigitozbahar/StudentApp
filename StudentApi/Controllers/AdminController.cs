using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Models;
using StudentApi.Service.Abstract;
using StudentApi.Service.Concrete;

namespace StudentApi.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("userList")]
        public async Task<IActionResult> UserList()
        {
            var users = await _adminService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("studentList")]
        public async Task<IActionResult> StudentList()
        {
            var students = await _adminService.GetAllStudentsAsync();
            return Ok(students);
        }

        [HttpGet("teacherList")]
        public async Task<IActionResult> TeacherList()
        {
            var teachers = await _adminService.GetAllTeachersAsync();
            return Ok(teachers);
        }

        [HttpPost("registerTeacher")]
        public async Task<ActionResult<ResponseModel>> RegisterTeacher(RegisterUserDTO model)
        {
            var response = await _adminService.RegisterTeacher(model.Email, model.Password, model.Name);

            if (response.Success == true)
            {
                return Ok(new ResponseModel
                {
                    Success = true,
                    Message = "Öğretmen Kaydedildi"
                });
            }
            return Ok(new ResponseModel
            {
                Success = false,
                Message = "Email Kullanımda"
            });
        }

        [HttpDelete("deleteUser")]
        public async Task<IActionResult> DeleteUser(string Id)
        {
            await _adminService.DeleteUserAsync(Id);
            return NoContent();
        }

        [HttpDelete("deleteStudentsBulk")]
        public async Task<IActionResult> DeleteStudentsBulk(List<string> Ids)
        {
            if (!Ids.Any())
            {
                return BadRequest();
            }

            await _adminService.DeleteStudentsBulkAsync(Ids);
            return NoContent();
        } 
    }
}

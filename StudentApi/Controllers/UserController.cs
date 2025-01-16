using Microsoft.AspNetCore.Mvc;
using StudentApi.Service.Abstract;
using StudentApi.Repos.Concrete;
using StudentApi.Models;
using StudentApi.Service.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using StudentApi.Data;
using Microsoft.Extensions.Configuration;

namespace StudentApi.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UserController(
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userService = userService;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Kullanıcı Adı/Şifre Yanlış"
                });
            }

            var result = await _signInManager.PasswordSignInAsync(user, request.Password, false, false);
            if (!result.Succeeded)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Kullanıcı Adı/Şifre Yanlış"
                });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();

            // Token oluştur
            var token = await _userService.Login(request.Email, request.Password);

            return Ok(new LoginResponse
            {
                Success = true,
                Token = token.Token,
                Role = role, // Role değerini doğrudan roles koleksiyonundan al
                Message = "Giriş Başarılı"
            });
        }

        [HttpPost("registerStudent")]
        public async Task<ActionResult<ResponseModel>> RegisterStudent(RegisterUserDTO model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Name = model.Name
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                return Ok(new ResponseModel
                {
                    Success = false,
                    Message = "Email Kullanımda"
                });
            }

            await _userManager.AddToRoleAsync(user, "Student");

            // Mevcut kayıt işlemini de gerçekleştir
            var response = await _userService.RegisterStudent(model.Email, model.Password, model.Name);

            return Ok(new ResponseModel
            {
                Success = true,
                Message = "Öğrenci Kaydedildi"
            });
        }

        [Authorize]
        [HttpPut("updateUser")]
        public async Task<IActionResult> UpdateUserAsync(UpdateUserDTO model)
        {
            if (model == null || string.IsNullOrEmpty(model.Id))
            {
                return BadRequest();
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null && user.Email != model.Email)
            {
                return NotFound("Email Kullanımda");
            }

            if (user != null)
            {
                user.Name = model.Name;
                user.Email = model.Email;
                await _userManager.UpdateAsync(user);
                
                if (!string.IsNullOrEmpty(model.Password))
                {
                    await _userManager.RemovePasswordAsync(user);
                    await _userManager.AddPasswordAsync(user, model.Password);
                }
            }

            var response = await _userService.UpdateUserAsync(model);
            if (!response.Success)
            {
                return NotFound(response.Message);
            }

            return Ok(response.Message);
        }

        [Authorize]
        [HttpGet("getStudent")]
        public async Task<ActionResult<GetUserDTO>> GetStudent(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Student"))
            {
                return NotFound("Öğrenci bulunamadı");
            }

            return Ok(new GetUserDTO
            {
                Id = Id,
                Name = user.Name,
                Email = user.Email
            });
        }

        [Authorize]
        [HttpGet("getTeacher")]
        public async Task<ActionResult<GetUserDTO>> GetTeacher(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Teacher"))
            {
                return NotFound("Öğretmen bulunamadı");
            }

            return Ok(new GetUserDTO
            {
                Id = Id,
                Name = user.Name,
                Email = user.Email
            });
        }
    }
}

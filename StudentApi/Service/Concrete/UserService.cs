using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Service.Abstract;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using StudentApi.Repos.Interface;
using StudentApi.Repos.Concrete;
using StudentApi.Models;
using Microsoft.AspNetCore.Identity;

namespace StudentApi.Service.Concrete
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(
            IUserRepository userRepository,
            UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<LoginResponse> Login(string Email, string Password)
        {
            var token = await _userRepository.LoginAsync(new LoginRequest { Email = Email, Password = Password });
            
            if (string.IsNullOrEmpty(token))
            {
                return new LoginResponse { Success = false, Message = "Giriş başarısız" };
            }

            return new LoginResponse 
            { 
                Success = true, 
                Token = token,
                Message = "Giriş başarılı"
            };
        }

        public async Task<ResponseModel> RegisterStudent(string Email, string Password, string Name)
        {
            var user = new ApplicationUser
            {
                UserName = Email,
                Email = Email,
                Name = Name
            };

            var result = await _userManager.CreateAsync(user, Password);
            if (!result.Succeeded)
            {
                return new ResponseModel { Success = false, Message = "Kayıt başarısız" };
            }

            await _userManager.AddToRoleAsync(user, "Student");
            return new ResponseModel { Success = true, Message = "Öğrenci kaydedildi" };
        }

        public async Task<GetUserDTO> GetStudentAsync(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Student"))
            {
                return null;
            }

            return new GetUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public async Task<GetUserDTO> GetTeacherAsync(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Teacher"))
            {
                return null;
            }

            return new GetUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public async Task<ResponseModel> UpdateUserAsync(UpdateUserDTO model)
        {
            return await _userRepository.UpdateUserAsync(model);
        }
    }
}

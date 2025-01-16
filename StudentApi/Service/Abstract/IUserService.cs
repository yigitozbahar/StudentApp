using Microsoft.AspNetCore.Identity.Data;
using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete;

namespace StudentApi.Service.Abstract
{
    public interface IUserService
    {
        Task<LoginResponse> Login(string Email, string Password);
        Task<ResponseModel> RegisterStudent(string Email, string Password, string Name);
        Task<ResponseModel> UpdateUserAsync(UpdateUserDTO model);
        Task<GetUserDTO> GetStudentAsync(string Id);
        Task<GetUserDTO> GetTeacherAsync(string Id);
    }
}

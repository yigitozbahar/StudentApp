using StudentUI.Models;

namespace StudentUI.Service.Abstract
{
    public interface ILoginService
    {
        Task<LoginResponse> Login(string Email, string Password);
        Task<ResponseModel> RegisterStudent(string Email, string Password, string Name);
        Task Logout();
    }
}

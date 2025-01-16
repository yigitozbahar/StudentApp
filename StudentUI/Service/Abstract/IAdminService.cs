using StudentUI.Models;

namespace StudentUI.Service.Abstract
{
    public interface IAdminService
    {
        Task<List<UserInfoDTO>> GetAllUsersAsync();
        Task DeleteUserAsync(string Id);
        Task UpdateUserAsync(UserInfoDTO user);
        Task DeleteBulkAsync(List<string> users);
        Task<ResponseModel> RegisterTeacher(string Email, string Password, string Name);

    }
}

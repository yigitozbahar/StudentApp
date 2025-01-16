using Microsoft.AspNetCore.Mvc;
using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Models;

namespace StudentApi.Repos.Interface
{
    public interface IAdminRepository : IRepository<DataContext>
    {
        Task<IEnumerable<object>> GetAllUsersAsync();
        Task<IEnumerable<object>> GetAllStudentsAsync();
        Task<IEnumerable<object>> GetAllTeachersAsync();
        Task<ResponseModel> RegisterTeacher(string Email, string Password, string Name);
        Task DeleteUserAsync(string Id);
        Task DeleteStudentsBulkAsync(List<string> Ids);
    }
}

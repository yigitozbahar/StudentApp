using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete;
using StudentApi.Repos.Interface;
using StudentApi.Service.Abstract;

namespace StudentApi.Service.Concrete
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;
        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<IEnumerable<object>> GetAllTeachersAsync()
        {
            return await _adminRepository.GetAllTeachersAsync();
        }

        public async Task<IEnumerable<object>> GetAllStudentsAsync()
        {
            return await _adminRepository.GetAllStudentsAsync();
        }

        public async Task<ResponseModel> RegisterTeacher(string Email, string Password, string Name)
        {
            return await _adminRepository.RegisterTeacher(Email, Password, Name);
        }

        public async Task DeleteStudentsBulkAsync(List<string> Ids)
        {
            await _adminRepository.DeleteStudentsBulkAsync(Ids);
        }

        public async Task DeleteUserAsync(string Id)
        {
            await _adminRepository.DeleteUserAsync(Id);
        }

        public async Task<IEnumerable<object>> GetAllUsersAsync()
        {
            return await _adminRepository.GetAllUsersAsync();
        }
    }
}

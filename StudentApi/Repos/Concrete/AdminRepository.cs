using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;
using StudentApi.Repos.Concrete.Base;
using StudentApi.Repos.Interface;
using Microsoft.AspNetCore.Identity;

namespace StudentApi.Repos.Concrete
{
    public class AdminRepository : Repository<IdentityContext>, IAdminRepository
    {
        private readonly IdentityContext _identityContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminRepository(
            IdentityContext identityContext,
            UserManager<ApplicationUser> userManager) : base(identityContext)
        {
            _identityContext = identityContext;
            _userManager = userManager;
        }

        public async Task<IEnumerable<object>> GetAllStudentsAsync()
        {
            var students = await _userManager.GetUsersInRoleAsync("Student");
            return students.Select(s => new
            {
                Id = s.Id,
                s.Name,
                s.Email
            });
        }

        public async Task<IEnumerable<object>> GetAllTeachersAsync()
        {
            var teachers = await _userManager.GetUsersInRoleAsync("Teacher");
            return teachers.Select(t => new
            {
                Id = t.Id,
                t.Name,
                t.Email
            });
        }

        public async Task<IEnumerable<object>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new
                {
                    Id = user.Id,
                    user.Name,
                    user.Email,
                    Role = roles.FirstOrDefault()
                });
            }

            return userList;
        }

        public async Task<ResponseModel> RegisterTeacher(string Email, string Password, string Name)
        {
            var existingUser = await _userManager.FindByEmailAsync(Email);
            if (existingUser != null)
            {
                return new ResponseModel { Success = false };
            }

            var user = new ApplicationUser
            {
                UserName = Email,
                Email = Email,
                Name = Name
            };

            var result = await _userManager.CreateAsync(user, Password);
            if (!result.Succeeded)
            {
                return new ResponseModel { Success = false };
            }

            await _userManager.AddToRoleAsync(user, "Teacher");
            return new ResponseModel { Success = true };
        }

        public async Task DeleteUserAsync(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null) return;

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();

            await _userManager.DeleteAsync(user);
        }

        public async Task DeleteStudentsBulkAsync(List<string> Ids)
        {
            foreach (var id in Ids)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null && await _userManager.IsInRoleAsync(user, "Student"))
                {
                    await _userManager.DeleteAsync(user);
                }
            }
        }
    }
}

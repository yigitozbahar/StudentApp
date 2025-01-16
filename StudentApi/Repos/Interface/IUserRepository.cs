using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Repos.Interface
{
    public interface IUserRepository : IRepository<IdentityContext>
    {
        Task<string> LoginAsync(LoginRequest model);
        Task<ResponseModel> UpdateUserAsync(UpdateUserDTO model);
    }
}

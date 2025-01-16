using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using StudentApi.Data;

namespace StudentApi.Repos.Interface
{
    public interface IExcelRepository : IRepository<DataContext>
    {
        Task<IActionResult> UploadStudentsAsync(IFormFile file);
    }
}

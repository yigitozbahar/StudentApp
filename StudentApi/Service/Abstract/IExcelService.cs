using Microsoft.AspNetCore.Mvc;

namespace StudentApi.Service.Abstract
{
    public interface IExcelService
    {
        Task<IActionResult> UploadStudentsAsync(IFormFile file);
    }
}

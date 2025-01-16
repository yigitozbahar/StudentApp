using OfficeOpenXml;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Service.Abstract;
using StudentApi.Entities;
using Microsoft.AspNetCore.Authorization;

namespace StudentApi.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/excel")]
    [ApiController]
    public class ExcelController : ControllerBase
    {
        private readonly IExcelService _excelService;

        public ExcelController(IExcelService excelService)
        {
            _excelService = excelService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("uploadStudentBulk")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest();
            }

            return await _excelService.UploadStudentsAsync(file);
        }
    }
}
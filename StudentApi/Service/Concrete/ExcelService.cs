using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Repos.Concrete;
using StudentApi.Repos.Interface;
using StudentApi.Service.Abstract;

namespace StudentApi.Service.Concrete
{
    public class ExcelService : IExcelService
    {
        private readonly IExcelRepository _excelRepository;

        public ExcelService(IExcelRepository excelRepository)
        {
            _excelRepository = excelRepository;

        }
        public async Task<IActionResult> UploadStudentsAsync(IFormFile file)
        {
            return await _excelRepository.UploadStudentsAsync(file);
        }
    }
}

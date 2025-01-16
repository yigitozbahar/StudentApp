using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Repos.Concrete.Base;
using StudentApi.Repos.Interface;
using Microsoft.AspNetCore.Identity;

namespace StudentApi.Repos.Concrete
{
    public class ExcelRepository : Repository<IdentityContext>, IExcelRepository
    {
        private readonly IdentityContext _identityContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public ExcelRepository(
            IdentityContext identityContext,
            UserManager<ApplicationUser> userManager) : base(identityContext)
        {
            _identityContext = identityContext;
            _userManager = userManager;
        }

        public async Task<IActionResult> UploadStudentsAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new BadRequestObjectResult("Boş dosya hatası.");

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    var user = new ApplicationUser
                    {
                        UserName = worksheet.Cells[row, 2].Text, // Email
                        Email = worksheet.Cells[row, 2].Text,
                        Name = worksheet.Cells[row, 1].Text
                    };

                    var result = await _userManager.CreateAsync(user, worksheet.Cells[row, 3].Text);
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, "Student");
                    }
                }

                return new OkObjectResult(new { Message = "Öğrenciler başarıyla kaydedildi." });
            }
            catch (Exception ex)
            {
                return new StatusCodeResult(500);
            }
        }
    }
}

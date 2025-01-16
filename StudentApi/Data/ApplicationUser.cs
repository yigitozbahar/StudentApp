using Microsoft.AspNetCore.Identity;

namespace StudentApi.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }
} 
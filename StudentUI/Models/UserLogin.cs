using System.ComponentModel.DataAnnotations;

namespace StudentUI.Models
{
    public class UserLogin
    {
        public string? Email { get;     set; }
        public string? Password { get; set; }
    }
}

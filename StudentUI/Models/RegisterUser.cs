using System.ComponentModel.DataAnnotations;

namespace StudentUI.Models
{
    public class RegisterUser
    {
        [EmailAddress, Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Name { get; set; }
    }
}

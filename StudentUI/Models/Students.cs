using System.ComponentModel.DataAnnotations;
namespace StudentUI.Models
{
    public class Students
    {
        [Key] public int StudentId { get; set; }
        [Required] public string? FirstName { get; set; }
        [Required] public string? LastName { get; set; }
        [Required, EmailAddress] public string? Email { get; set; }
    }
}

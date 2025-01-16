using System.ComponentModel.DataAnnotations;


namespace StudentUI.Models
{
    public class UserAccount
    {
        [Key]
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int RoleId { get; set; }

        public Role Role { get; set; }
        public Teacher? Teacher { get; set; }
        public Student? Student { get; set; }
    }
}

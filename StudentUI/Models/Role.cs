using System.ComponentModel.DataAnnotations;


namespace StudentUI.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public ICollection<UserAccount> UserAccounts { get; set; }
    }

}

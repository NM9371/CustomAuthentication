using System.ComponentModel.DataAnnotations;

namespace CustomAuthentication.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] HashSalt { get; set; }

    }

    public class UserDTO
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class UserPasswordUpdateModel
    {
        [Key]
        public string OldLogin { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

    }

}
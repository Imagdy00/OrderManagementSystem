// Models/User.cs
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public Role Role { get; set; }
    }
}
using OrderManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        public Role Role { get; set; } // 'Admin' or 'Customer'
    }
}
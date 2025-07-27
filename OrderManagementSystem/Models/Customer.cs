// Models/Customer.cs
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        // علاقة واحد-للكثير: العميل لديه عدة طلبات
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
// Models/OrderItem.cs
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // السعر وقت الشراء
        public decimal Discount { get; set; }

        // علاقات التنقل
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
// DTOs/OrderItemRequest.cs
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class OrderItemRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
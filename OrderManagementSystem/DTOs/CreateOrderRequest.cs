// DTOs/CreateOrderRequest.cs
using OrderManagementSystem.Services;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        [MinLength(1)] // يجب أن يحتوي الطلب على عنصر واحد على الأقل
        public List<OrderItemRequest> OrderItems { get; set; }

        [Required]
        public string PaymentMethod { get; set; } // "Credit Card" or "PayPal"
    }
}
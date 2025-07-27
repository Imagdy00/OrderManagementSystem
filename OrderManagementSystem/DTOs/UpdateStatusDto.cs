// DTOs/UpdateStatusDto.cs
using OrderManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class UpdateStatusDto
    {
        [Required]
        // نتأكد أن القيمة المدخلة هي من ضمن قيم الـ Enum
        [EnumDataType(typeof(OrderStatus))]
        public OrderStatus Status { get; set; }
    }
}
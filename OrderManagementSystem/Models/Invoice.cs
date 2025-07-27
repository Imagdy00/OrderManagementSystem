// Models/Invoice.cs
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }

        // علاقة التنقل
        public Order Order { get; set; }
    }
}
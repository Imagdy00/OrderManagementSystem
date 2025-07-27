using OrderManagementSystem.Models;
using System;
using System.Threading.Tasks;

namespace OrderManagementSystem.Services
{
    public class ConsoleEmailService : IEmailService
    {
        public Task SendOrderStatusUpdateEmailAsync(string customerEmail, int orderId, OrderStatus newStatus)
        {
            // في نظام حقيقي، هنا يكون كود إرسال الإيميل
            // للتبسيط، سنقوم فقط بالطباعة في الـ Console
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Simulating sending email...");
            Console.WriteLine($"To: {customerEmail}");
            Console.WriteLine($"Subject: Order Status Update for Order #{orderId}");
            Console.WriteLine($"Body: Dear customer, the status of your order #{orderId} has been updated to: {newStatus}.");
            Console.WriteLine("Email sent successfully (simulation).");
            Console.WriteLine("-------------------------------------------");

            // نرجع Task مكتمل لأن العملية غير متزامنة
            return Task.CompletedTask;
        }
    }
}
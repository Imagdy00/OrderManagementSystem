using OrderManagementSystem.Models;
using System.Threading.Tasks;

namespace OrderManagementSystem.Services
{
    public interface IEmailService
    {
        Task SendOrderStatusUpdateEmailAsync(string customerEmail, int orderId, OrderStatus newStatus);
    }
}
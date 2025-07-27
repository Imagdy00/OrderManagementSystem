using OrderManagementSystem.DTOs; // <-- 1. إضافة using لمجلد DTOs
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services
{
    // 2. تم حذف تعريفات CreateOrderRequest و OrderItemRequest من هنا

    public interface IOrderService
    {
        // 3. الآن هذا التعريف سيستخدم الكلاسات من مجلد DTOs
        Task<Order> CreateOrderAsync(CreateOrderRequest request);
    }
}
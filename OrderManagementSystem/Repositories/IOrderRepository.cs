using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> GetByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetAllAsync();
        Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
        Task AddAsync(Order order);
        void Update(Order order);
        Task<int> SaveChangesAsync();
    }
}
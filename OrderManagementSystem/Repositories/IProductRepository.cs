using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories
{
    public interface IProductRepository
    {
        Task<Product> GetByIdAsync(int productId);
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        void Update(Product product);
        Task<int> SaveChangesAsync();
    }
}
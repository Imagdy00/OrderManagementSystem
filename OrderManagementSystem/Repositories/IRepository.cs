// Repositories/IRepository.cs
using System.Linq.Expressions;

namespace OrderManagementSystem.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity); // عادة ما تكون عمليات التحديث غير متزامنة في EF Core
        void Remove(T entity);
        Task<int> SaveChangesAsync(); // لحفظ التغييرات
    }
}
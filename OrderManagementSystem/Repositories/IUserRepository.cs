using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByUsernameAsync(string username);
        Task AddAsync(User user);
    }
}
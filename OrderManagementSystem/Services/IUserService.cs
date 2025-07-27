using OrderManagementSystem.DTOs;

namespace OrderManagementSystem.Services
{
    public interface IUserService
    {
        Task<bool> RegisterUserAsync(RegisterDto registerDto);
        Task<string> LoginUserAsync(LoginDto loginDto);
    }
}
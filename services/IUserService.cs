using FitLife.Models;

namespace FitLife.Services
{
    public interface IUserService
    {
        Task<User?> LoginAsync(string email, string password);
        Task<User> RegisterAsync(User user);
        Task<List<User>> GetUsersAsync();
        Task<User?> GetUserByIdAsync(string id);
        Task DeleteUserAsync(string id);
        Task<bool> EmailExistsAsync(string email);
    }
}

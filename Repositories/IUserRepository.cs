using ChatBotApi.Models;

namespace ChatBotApi.Repositories;

public interface IUserRepository
{
    Task<User> CreateAsync(User user);
    Task<User?> GetByEmailAsync(string email);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(User user);
}
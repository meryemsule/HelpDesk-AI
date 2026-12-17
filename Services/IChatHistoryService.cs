using ChatBotApi.Models;

namespace ChatBotApi.Services;

public interface IChatHistoryService
{
    Task<int> CreateAsync(
        int userId,
        ChatCategory category
    );

    Task<List<ChatHistory>> GetByUserIdAsync(
        int userId
    );

    Task<ChatHistory?> GetByIdAsync(int id);
}
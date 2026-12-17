using ChatBotApi.Models;

namespace ChatBotApi.Repositories;

public interface IChatHistoryRepository
{
    Task<ChatHistory> CreateAsync(ChatHistory chatHistory);
    Task<List<ChatHistory>> GetByUserIdAsync(int userId);
    Task<ChatHistory?> GetByIdAsync(int id);
}
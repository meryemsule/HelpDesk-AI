using ChatBotApi.Models;
using ChatBotApi.Repositories;

namespace ChatBotApi.Services;

public class ChatHistoryService : IChatHistoryService
{
    private readonly IChatHistoryRepository _chatHistoryRepository;

    public ChatHistoryService(
        IChatHistoryRepository chatHistoryRepository)
    {
        _chatHistoryRepository = chatHistoryRepository;
    }

    public async Task<int> CreateAsync(
        int userId,
        ChatCategory category)
    {
        var chatHistory = new ChatHistory
        {
            UserId = userId,
            Category = category
        };

        var createdChat =
            await _chatHistoryRepository.CreateAsync(chatHistory);

        return createdChat.Id;
    }

    public async Task<List<ChatHistory>> GetByUserIdAsync(
        int userId)
    {
        return await _chatHistoryRepository
            .GetByUserIdAsync(userId);
    }

    public async Task<ChatHistory?> GetByIdAsync(int id)
    {
        return await _chatHistoryRepository
            .GetByIdAsync(id);
    }
}
using ChatBotApi.Models;

namespace ChatBotApi.Repositories;

public interface IChatMessageRepository
{
    Task<List<ChatMessage>> RecentAsync(int id, CancellationToken ct);
    Task SaveExchangeAsync(int id, string question, string answer, CancellationToken ct);

    Task<ChatMessage> CreateAsync(ChatMessage message);

    Task<List<ChatMessage>> GetByChatHistoryIdAsync(
        int chatHistoryId);
}
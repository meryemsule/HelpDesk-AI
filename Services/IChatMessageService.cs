using ChatBotApi.Models;

namespace ChatBotApi.Services;

public interface IChatMessageService
{
    Task<List<ChatMessage>> RecentAsync(int id, CancellationToken ct);
    Task SaveExchangeAsync(int id, string question, string answer, CancellationToken ct);

    Task<ChatMessage> CreateAsync(
        int chatHistoryId,
        string message,
        SenderType senderType);

    Task<List<ChatMessage>> GetByChatHistoryIdAsync(
        int chatHistoryId);
}
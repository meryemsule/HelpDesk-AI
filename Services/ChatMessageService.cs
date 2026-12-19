using ChatBotApi.Models;
using ChatBotApi.Repositories;

namespace ChatBotApi.Services;

public class ChatMessageService : IChatMessageService
{
    private readonly IChatMessageRepository _repository;

    public ChatMessageService(
        IChatMessageRepository repository)
    {
        _repository = repository;
    }

    public Task<List<ChatMessage>> RecentAsync(int id, CancellationToken ct) =>
        _repository.RecentAsync(id, ct);

    public Task SaveExchangeAsync(int id, string question, ChatBotApi.DTOs.AssistantReply answer, CancellationToken ct) =>
        _repository.SaveExchangeAsync(id, question, answer, ct);

    public async Task<ChatMessage> CreateAsync(
        int chatHistoryId,
        string message,
        SenderType senderType)
    {
        var chatMessage = new ChatMessage
        {
            ChatHistoryId = chatHistoryId,
            Message = message,
            SenderType = (int)senderType
        };

        return await _repository.CreateAsync(chatMessage);
    }

    public async Task<List<ChatMessage>> GetByChatHistoryIdAsync(
        int chatHistoryId)
    {
        return await _repository
            .GetByChatHistoryIdAsync(chatHistoryId);
    }
}
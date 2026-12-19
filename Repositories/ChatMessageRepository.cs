using ChatBotApi.Data;
using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Repositories;

public class ChatMessageRepository : IChatMessageRepository
{
    private readonly AppDbContext _context;

    public ChatMessageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ChatMessage>> RecentAsync(int id, CancellationToken ct)
    {
        var rows = await _context.ChatMessages.AsNoTracking().Where(m => m.ChatHistoryId == id)
            .OrderByDescending(m => m.Id).Take(10).ToListAsync(ct);
        rows.Reverse();
        return rows;
    }

    public async Task SaveExchangeAsync(int id, string question, ChatBotApi.DTOs.AssistantReply answer, CancellationToken ct)
    {
        _context.ChatMessages.AddRange(
            new ChatMessage { ChatHistoryId = id, SenderType = (int)SenderType.User, Message = question },
            new ChatMessage { ChatHistoryId = id, SenderType = (int)SenderType.Bot, Message = answer.Message,
                ReplyJson = System.Text.Json.JsonSerializer.Serialize(
                    new ChatBotApi.DTOs.ReplyMetadata(answer.Mode, answer.Sources)) });
        await _context.SaveChangesAsync(ct);
    }

    public async Task<ChatMessage> CreateAsync(
        ChatMessage message)
    {
        _context.ChatMessages.Add(message);
        await _context.SaveChangesAsync();

        return message;
    }

    public async Task<List<ChatMessage>> GetByChatHistoryIdAsync(
        int chatHistoryId)
    {
        return await _context.ChatMessages
            .Where(x => x.ChatHistoryId == chatHistoryId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
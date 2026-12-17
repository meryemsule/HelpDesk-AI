using ChatBotApi.Data;
using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Repositories;

public class ChatHistoryRepository : IChatHistoryRepository
{
    private readonly AppDbContext _context;

    public ChatHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ChatHistory> CreateAsync(
        ChatHistory chatHistory)
    {
        _context.ChatHistories.Add(chatHistory);

        await _context.SaveChangesAsync();

        return chatHistory;
    }

    public async Task<List<ChatHistory>> GetByUserIdAsync(
        int userId)
    {
        return await _context.ChatHistories
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<ChatHistory?> GetByIdAsync(int id)
    {
        return await _context.ChatHistories
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
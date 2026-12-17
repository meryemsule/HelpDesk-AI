using ChatBotApi.Data;
using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Services;

public class HelpDeskService : IHelpDeskService
{
    private readonly HelpDeskDbContext _context;

    public HelpDeskService(HelpDeskDbContext context)
    {
        _context = context;
    }

    public async Task<List<FAQ>> GetFaqsByCategoryAsync(
        int categoryId)
    {
        return await _context.FAQs
            .Where(x =>
                x.CategoryId == categoryId &&
                x.IsActive)
            .OrderBy(x => x.OrderNumber)
            .ToListAsync();
    }
}
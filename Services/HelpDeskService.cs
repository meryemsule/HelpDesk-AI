using ChatBotApi.Data;
using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Services;

public class HelpDeskService(HelpDeskDbContext db) : IHelpDeskService
{
    private IQueryable<FAQ> Active(int category) =>
        db.FAQs.AsNoTracking().Where(f => f.CategoryId == category && f.IsActive);

    public Task<List<string>> SuggestionsAsync(int category, CancellationToken ct) =>
        Active(category).OrderBy(f => f.OrderNumber).ThenBy(f => f.Id)
            .Select(f => f.Question).Take(3).ToListAsync(ct);

    public Task<FAQ?> ExactAsync(int category, string question, CancellationToken ct) =>
        Active(category)
            .Where(f => EF.Functions.Collate(f.Question.Trim(), "Turkish_100_CI_AS") == question)
            .OrderBy(f => f.OrderNumber).ThenBy(f => f.Id)
            .FirstOrDefaultAsync(ct);

    public Task<List<FAQ>> ContextAsync(int category, string question, int[] ids, CancellationToken ct)
    {
        var query = Active(category);
        if (ids.Length > 0)
            return query.Where(f => ids.Contains(f.Id)).ToListAsync(ct);

        return query.OrderByDescending(f => EF.Functions.Collate(f.Question.Trim(), "Turkish_100_CI_AS") == question)
            .ThenBy(f => f.OrderNumber).ThenBy(f => f.Id)
            .Take(8).ToListAsync(ct);
    }
}

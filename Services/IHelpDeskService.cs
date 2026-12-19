using ChatBotApi.Models;

namespace ChatBotApi.Services;

public interface IHelpDeskService
{
    Task<List<string>> SuggestionsAsync(int category, CancellationToken ct);
    Task<FAQ?> ExactAsync(int category, string question, CancellationToken ct);
    Task<List<FAQ>> ContextAsync(int category, string question, int[] ids, CancellationToken ct);
}

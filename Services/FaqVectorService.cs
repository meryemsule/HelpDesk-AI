using ChatBotApi.Data;
using ChatBotApi.DTOs;
using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Services;

public class FaqVectorService(HelpDeskDbContext db, EmbeddingService embedding, QdrantService vectors)
{
    public async Task<int> IndexAsync(int? faqId, CancellationToken ct)
    {
        await vectors.EnsureCollectionAsync(embedding, ct);
        var query = db.FAQs.AsNoTracking().Where(f => f.IsActive);
        if (faqId.HasValue) query = query.Where(f => f.Id == faqId.Value);
        var count = 0;
        await foreach (var faq in query.OrderBy(f => f.Id).AsAsyncEnumerable().WithCancellation(ct))
        {
            var vector = await embedding.EmbedAsync($"{faq.Question}\n{faq.Answer}", ct);
            await vectors.UpsertAsync(faq, vector, ct);
            count++;
        }
        return count;
    }

    public async Task<List<FaqSource>> SearchAsync(string text, int categoryId, int limit, CancellationToken ct)
    {
        if (!vectors.Enabled) throw new IntegrationDisabledException("Qdrant kapalı.");
        var hits = await vectors.SearchAsync(categoryId, await embedding.EmbedAsync(text, ct), limit, ct);
        var ids = hits.Select(h => h.Id).ToArray();
        var active = await db.FAQs.AsNoTracking()
            .Where(f => f.IsActive && f.CategoryId == categoryId && ids.Contains(f.Id))
            .Select(f => new { f.Id, f.Question }).ToDictionaryAsync(f => f.Id, ct);
        return hits.Where(h => active.ContainsKey(h.Id))
            .Select(h => new FaqSource(h.Id, active[h.Id].Question, h.Score)).ToList();
    }
}

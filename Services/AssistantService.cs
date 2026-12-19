using ChatBotApi.DTOs;
using ChatBotApi.Models;

namespace ChatBotApi.Services;

public class AssistantService(AiService ai, IHelpDeskService desk, FaqVectorService index,
    QdrantService vectors, IConfiguration config, ILogger<AssistantService> log)
{
    public int CategoryId(ChatCategory category) =>
        config.GetValue<int?>($"HelpDeskCategories:{category}") ?? (category == ChatCategory.Teknik ? 53 : 0);

    public async Task<AssistantReply> AskAsync(AskRequest request, IReadOnlyList<ChatMessage> history, CancellationToken ct)
    {
        var categoryId = CategoryId(request.Category);
        var question = request.Message.Trim();
        if (!ai.Configured)
        {
            var match = await desk.ExactAsync(categoryId, question, ct);
            return match == null
                ? new("AI bağlantısı yapılandırılmadı. Bu kategoride eşleşen bir SSS kaydı bulunamadı.", "offline", [])
                : new("SSS yanıtı (AI kapalı) — " + match.Answer, "faq", [new(match.Id, match.Question)]);
        }

        List<FaqSource> sources = [];
        var mode = "ai";
        if (vectors.Enabled)
        {
            try
            {
                var ranked = await index.SearchAsync(question, categoryId, 4, ct);
                if (ranked.Count > 0)
                {
                    sources = ranked;
                    mode = "rag";
                }
            }
            catch (Exception ex) when (!ct.IsCancellationRequested &&
                ex is Grpc.Core.RpcException or HttpRequestException or System.Text.Json.JsonException
                    or IntegrationDisabledException or OperationCanceledException)
            {
                log.LogWarning("Vektör araması yapılamadı ({Type}). SQL kayıtları kullanılacak.", ex.GetType().Name);
            }
        }

        var faqs = await desk.ContextAsync(categoryId, question, sources.Select(s => s.Id).ToArray(), ct);
        if (mode == "ai")
            sources = faqs.Select(f => new FaqSource(f.Id, f.Question)).ToList();
        var context = string.Join("\n\n", sources.Join(faqs, s => s.Id, f => f.Id,
            (_, f) => $"Soru: {f.Question}\nCevap: {f.Answer}"));
        var prompt = "Türkçe yanıt veren bir HelpDesk asistanısın. Yalnızca aşağıdaki SSS kayıtlarını kaynak olarak kullan. " +
            "Geçmişi sadece soruyu anlamak için kullan. Kaynaklarda yanıt yoksa bunu belirt.\n" + context;
        var answer = await ai.SendMessageAsync(question, prompt, history, ct);
        return new(answer, mode, sources);
    }
}

using System.Text.Json;

namespace ChatBotApi.Services;

public class EmbeddingService(AiService ai, IConfiguration cfg)
{
    public async Task<float[]> EmbedAsync(string input, CancellationToken ct)
    {
        var model = cfg["AiApi:EmbeddingModel"];
        if (string.IsNullOrWhiteSpace(model))
            throw new IntegrationDisabledException("Embedding modeli yapılandırılmadı.");
        using var result = await ai.PostAsync("embeddings", new { model, input }, ct);
        if (result.RootElement.ValueKind != JsonValueKind.Object || !result.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array || data.GetArrayLength() == 0
            || data[0].ValueKind != JsonValueKind.Object || !data[0].TryGetProperty("embedding", out var embedding))
            throw new JsonException("Vektör alınamadı.");
        var values = embedding.Deserialize<float[]>();
        if (values == null || values.Length == 0 || values.Any(x => !float.IsFinite(x)))
            throw new JsonException("Geçersiz vektör.");
        return values;
    }
}

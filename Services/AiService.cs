using System.Net.Http.Headers;
using System.Text.Json;
using ChatBotApi.Models;

namespace ChatBotApi.Services;

public class AiService(HttpClient http, IConfiguration cfg)
{
    public bool Configured => Uri.TryCreate(cfg["AiApi:BaseUrl"], UriKind.Absolute, out var uri)
        && (uri.Scheme == "https" || (uri.IsLoopback && uri.Scheme == "http"))
        && !string.IsNullOrWhiteSpace(cfg["AiApi:ApiKey"]);

    public async Task<string> SendMessageAsync(string message, string prompt,
        IReadOnlyList<ChatMessage> history, CancellationToken ct)
    {
        var messages = new List<object> { new { role = "system", content = prompt } };
        foreach (var item in history)
            messages.Add(new {
                role = item.SenderType == (int)SenderType.User ? "user" : "assistant",
                content = item.Message[..Math.Min(2000, item.Message.Length)]
            });
        messages.Add(new { role = "user", content = message });

        using var result = await PostAsync("chat/completions",
            new { model = cfg["AiApi:ChatModel"] ?? "auto", messages, stream = false }, ct);
        if (result.RootElement.ValueKind == JsonValueKind.Object && result.RootElement.TryGetProperty("choices", out var choices)
            && choices.ValueKind == JsonValueKind.Array && choices.GetArrayLength() > 0
            && choices[0].ValueKind == JsonValueKind.Object
            && choices[0].TryGetProperty("message", out var response)
            && response.ValueKind == JsonValueKind.Object && response.TryGetProperty("content", out var content)
            && content.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(content.GetString()))
            return content.GetString()!;
        throw new JsonException("AI yanıtı boş.");
    }

    internal async Task<JsonDocument> PostAsync(string path, object body, CancellationToken ct)
    {
        if (!Configured) throw new IntegrationDisabledException("AI bağlantısı yapılandırılmadı.");
        using var request = new HttpRequestMessage(HttpMethod.Post,
            $"{cfg["AiApi:BaseUrl"]!.TrimEnd('/')}/{path}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", cfg["AiApi:ApiKey"]);
        request.Content = JsonContent.Create(body);
        using var response = await http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(ct));
    }
}

public class IntegrationDisabledException(string message) : Exception(message);

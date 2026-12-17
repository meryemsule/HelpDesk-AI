using ChatBotApi.DTOs;
using ChatBotApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotApi.Controllers;

[ApiController, Authorize, Route("api/ai")]
public class AiController(AssistantService assistant, AiService ai, QdrantService vectors) : ControllerBase
{
    [HttpGet("status")]
    public IActionResult Status() => Ok(new {
        aiConfigured = ai.Configured, vectorSearchEnabled = vectors.Enabled,
        mode = ai.Configured ? "ai" : "faq"
    });

    // Tek seferlik sorular sohbet geçmişine yazılmaz.
    [HttpPost("ask")]
    public Task<AssistantReply> Ask(AskRequest request, CancellationToken ct) =>
        assistant.AskAsync(request, [], ct);

    [Authorize(Roles = "Admin")]
    [HttpPost("embedding")]
    public async Task<IActionResult> Embedding(EmbeddingRequest request,
        [FromServices] EmbeddingService service, CancellationToken ct)
    {
        var vector = await service.EmbedAsync(request.Text, ct);
        return Ok(new { dimensions = vector.Length, vector });
    }
}

public record EmbeddingRequest([System.ComponentModel.DataAnnotations.Required,
    System.ComponentModel.DataAnnotations.StringLength(4000)] string Text);

using ChatBotApi.DTOs;
using ChatBotApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatBotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IChatHistoryService _chatHistoryService;
    private readonly IChatMessageService _chatMessageService;
    private readonly AssistantService _assistant;

    public ChatController(IChatHistoryService histories, IChatMessageService messages, AssistantService assistant)
    {
        _chatHistoryService = histories;
        _chatMessageService = messages;
        _assistant = assistant;
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("suggestions/{category:int}")]
    public async Task<IActionResult> Suggestions(int category, [FromServices] IHelpDeskService desk, CancellationToken ct)
    {
        var value = (ChatBotApi.Models.ChatCategory)category;
        if (!Enum.IsDefined(value)) return BadRequest();
        return Ok(await desk.SuggestionsAsync(_assistant.CategoryId(value), ct));
    }

    [HttpPost("message")]
    public async Task<IActionResult> SendMessage(ChatMessageRequest request, CancellationToken ct)
    {
        var history = await _chatHistoryService.GetByIdAsync(request.ChatHistoryId);
        if (history == null || history.UserId != UserId) return NotFound("Sohbet bulunamadı.");

        var recent = await _chatMessageService.RecentAsync(history.Id, ct);
        var reply = await _assistant.AskAsync(new(request.Message, history.Category), recent, ct);
        await _chatMessageService.SaveExchangeAsync(history.Id, request.Message.Trim(), reply, ct);
        return Ok(reply);
    }

    [HttpGet("message/{chatHistoryId}")]
    public async Task<IActionResult> GetMessages(
        int chatHistoryId)
    {
        var history = await _chatHistoryService.GetByIdAsync(chatHistoryId);
        if (history == null || history.UserId != UserId) return NotFound("Sohbet bulunamadı.");

        var messages = await _chatMessageService
            .GetByChatHistoryIdAsync(chatHistoryId);

        return Ok(messages.Select(m =>
        {
            var meta = m.ReplyJson is null ? null :
                System.Text.Json.JsonSerializer.Deserialize<ReplyMetadata>(m.ReplyJson);
            return new { m.Id, m.Message, m.SenderType, m.ChatHistoryId,
                Mode = meta?.Mode, Sources = meta?.Sources ?? [] };
        }));
    }

    [HttpPost("history")]
    public async Task<IActionResult> CreateHistory(
        [FromBody] CreateChatHistoryRequest request)
    {

        if (!Enum.IsDefined(request.Category)) return BadRequest();
        var chatHistoryId = await _chatHistoryService
            .CreateAsync(UserId, request.Category);

        return Ok(new
        {
            id = chatHistoryId
        });
    }

    [HttpDelete("history/{id:int}")]
    public async Task<IActionResult> DeleteHistory(int id, [FromServices] ChatBotApi.Data.AppDbContext db)
    {
        var history = await db.ChatHistories.FindAsync(id);
        if (history == null || history.UserId != UserId)
            return NotFound();
        db.ChatHistories.Remove(history);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistories()
    {

        var histories = await _chatHistoryService
            .GetByUserIdAsync(UserId);

        return Ok(histories);
    }
}


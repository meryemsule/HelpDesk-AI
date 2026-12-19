using System.ComponentModel.DataAnnotations;
using ChatBotApi.Models;

namespace ChatBotApi.DTOs;

public record AskRequest(
    [Required, StringLength(4000)] string Message,
    [EnumDataType(typeof(ChatCategory))] ChatCategory Category);

public record VectorSearchRequest(
    [Required, StringLength(4000)] string Question,
    [EnumDataType(typeof(ChatCategory))] ChatCategory Category,
    [Range(1, 20)] int Limit = 4);

public record FaqSource(int Id, string Question, float? Score = null);
public record AssistantReply(string Message, string Mode, IReadOnlyList<FaqSource> Sources);
public record VectorHit(int Id, float Score);
public record ChatMessageRequest([Range(1, int.MaxValue)] int ChatHistoryId,
    [Required, StringLength(4000)] string Message);
public record CreateChatHistoryRequest([EnumDataType(typeof(ChatCategory))] ChatCategory Category);

public record ReplyMetadata(string Mode, IReadOnlyList<FaqSource> Sources);

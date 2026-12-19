namespace ChatBotApi.Models;

public class ChatMessage
{
    public int Id { get; set; }

    public int ChatHistoryId { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? ReplyJson { get; set; }

    public int SenderType { get; set; }

    public ChatHistory ChatHistory { get; set; } = null!;
}
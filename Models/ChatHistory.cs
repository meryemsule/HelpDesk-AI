namespace ChatBotApi.Models;

public class ChatHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public ChatCategory Category { get; set; }

    public User User { get; set; } = null!;

    public ICollection<ChatMessage> Messages { get; set; }
        = new List<ChatMessage>();
}
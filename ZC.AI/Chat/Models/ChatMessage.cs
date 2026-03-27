namespace ZC.AI.Chat.Models;

public class ChatMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public MessageRole Role { get; init; }
    public string Content { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public List<ChatIntent>? IntentsUsed { get; init; }
}

public enum MessageRole
{
    User,
    Assistant
}

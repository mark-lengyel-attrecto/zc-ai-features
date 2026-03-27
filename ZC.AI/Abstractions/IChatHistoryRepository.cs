using ZC.AI.Chat.Models;

namespace ZC.AI.Abstractions;

public interface IChatHistoryRepository
{
    Task<List<ChatMessage>> GetHistoryAsync(Guid sessionId, int limit = 10, CancellationToken ct = default);
    Task SaveAsync(Guid sessionId, ChatMessage message, CancellationToken ct = default);
}

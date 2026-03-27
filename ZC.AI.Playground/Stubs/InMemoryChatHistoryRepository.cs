using ZC.AI.Abstractions;
using ZC.AI.Chat.Models;

namespace ZC.AI.Playground.Stubs;

public class InMemoryChatHistoryRepository : IChatHistoryRepository
{
    private readonly Dictionary<Guid, List<ChatMessage>> _store = new();

    public Task<List<ChatMessage>> GetHistoryAsync(Guid sessionId, int limit = 10, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(sessionId, out var messages))
            return Task.FromResult(new List<ChatMessage>());

        return Task.FromResult(messages.TakeLast(limit).ToList());
    }

    public Task SaveAsync(Guid sessionId, ChatMessage message, CancellationToken ct = default)
    {
        if (!_store.ContainsKey(sessionId))
            _store[sessionId] = [];

        _store[sessionId].Add(message);
        return Task.CompletedTask;
    }
}

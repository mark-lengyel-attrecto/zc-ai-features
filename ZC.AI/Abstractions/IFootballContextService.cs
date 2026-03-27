using ZC.AI.Chat.Models;

namespace ZC.AI.Abstractions;

public interface IFootballContextService
{
    Task<string> GetContextAsync(List<ChatIntent> intents, CancellationToken ct = default);
}

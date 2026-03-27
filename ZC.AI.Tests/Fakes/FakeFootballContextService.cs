using ZC.AI.Abstractions;
using ZC.AI.Chat.Models;

namespace ZC.AI.Tests.Fakes;

public class FakeFootballContextService : IFootballContextService
{
    private readonly string _context;

    public FakeFootballContextService(string context = "Stub tournament context.")
    {
        _context = context;
    }

    public Task<string> GetContextAsync(List<ChatIntent> intents, CancellationToken ct = default)
        => Task.FromResult(_context);
}

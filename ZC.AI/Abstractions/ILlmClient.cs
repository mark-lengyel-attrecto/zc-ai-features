namespace ZC.AI.Abstractions;

public interface ILlmClient
{
    Task<string> CompleteAsync(string prompt, CancellationToken ct = default);
    IAsyncEnumerable<string> StreamAsync(string prompt, CancellationToken ct = default);
}

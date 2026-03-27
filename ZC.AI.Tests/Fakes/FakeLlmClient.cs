using System.Runtime.CompilerServices;
using ZC.AI.Abstractions;

namespace ZC.AI.Tests.Fakes;

public class FakeLlmClient : ILlmClient
{
    private readonly string _response;

    public FakeLlmClient(string response = "This is a fake response.")
    {
        _response = response;
    }

    public Task<string> CompleteAsync(string prompt, CancellationToken ct = default)
        => Task.FromResult(_response);

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        foreach (var word in _response.Split(' '))
        {
            yield return word + " ";
            await Task.Delay(1, ct);
        }
    }
}

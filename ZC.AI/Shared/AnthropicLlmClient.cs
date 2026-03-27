using System.Runtime.CompilerServices;
using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using Anthropic.SDK.Common;
using Microsoft.Extensions.Options;
using ZC.AI.Abstractions;
using ZC.AI.Options;

namespace ZC.AI.Shared;

/// <summary>
/// LLM client backed by Anthropic.SDK v5.x.
/// Swap this class out to change the underlying model provider without touching any other code.
/// </summary>
public class AnthropicLlmClient : ILlmClient
{
    private readonly AnthropicClient _client;
    private readonly AiOptions _options;

    public AnthropicLlmClient(IOptions<AiOptions> options)
    {
        _options = options.Value;
        _client = new AnthropicClient(_options.ApiKey);
    }

    public async Task<string> CompleteAsync(string prompt, CancellationToken ct = default)
    {
        var response = await _client.Messages.GetClaudeMessageAsync(BuildParameters(prompt), ct);
        return response.Message.ToString() ?? string.Empty;
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        await foreach (var res in _client.Messages.StreamClaudeMessageAsync(BuildParameters(prompt), ct))
        {
            if (res.Delta?.Text != null)
                yield return res.Delta.Text;
        }
    }

    private MessageParameters BuildParameters(string prompt) => new()
    {
        Model = _options.Model,
        MaxTokens = _options.MaxTokens,
        Messages = [new Message(RoleType.User, prompt)]
    };
}

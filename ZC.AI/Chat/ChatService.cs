using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Extensions.Options;
using ZC.AI.Abstractions;
using ZC.AI.Chat.Models;
using ZC.AI.Options;

namespace ZC.AI.Chat;

public class ChatService
{
    private readonly IIntentClassifier _intentClassifier;
    private readonly IFootballContextService _footballContext;
    private readonly IChatHistoryRepository _history;
    private readonly ILlmClient _llm;
    private readonly PromptBuilder _promptBuilder;
    private readonly AiOptions _options;

    public ChatService(
        IIntentClassifier intentClassifier,
        IFootballContextService footballContext,
        IChatHistoryRepository history,
        ILlmClient llm,
        PromptBuilder promptBuilder,
        IOptions<AiOptions> options)
    {
        _intentClassifier = intentClassifier;
        _footballContext = footballContext;
        _history = history;
        _llm = llm;
        _promptBuilder = promptBuilder;
        _options = options.Value;
    }

    public async IAsyncEnumerable<string> HandleAsync(
        Guid sessionId,
        string userMessage,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var history = await _history.GetHistoryAsync(sessionId, _options.MaxHistoryTurns, ct);
        var intents = await _intentClassifier.ClassifyAsync(userMessage, ct);
        var context = await _footballContext.GetContextAsync(intents, ct);
        var prompt = _promptBuilder.Build(context, history, userMessage);

        await _history.SaveAsync(sessionId, new ChatMessage
        {
            Role = MessageRole.User,
            Content = userMessage
        }, ct);

        var fullReply = new StringBuilder();

        await foreach (var chunk in _llm.StreamAsync(prompt, ct))
        {
            fullReply.Append(chunk);
            yield return chunk;
        }

        await _history.SaveAsync(sessionId, new ChatMessage
        {
            Role = MessageRole.Assistant,
            Content = fullReply.ToString(),
            IntentsUsed = intents
        }, ct);
    }
}

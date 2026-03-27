using ZC.AI.Chat.Models;

namespace ZC.AI.Abstractions;

public interface IIntentClassifier
{
    Task<List<ChatIntent>> ClassifyAsync(string userMessage, CancellationToken ct = default);
}

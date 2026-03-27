using System.Text.Json;
using ZC.AI.Abstractions;
using ZC.AI.Chat.Models;

namespace ZC.AI.Chat;

public class IntentClassifier : IIntentClassifier
{
    private readonly ILlmClient _llm;
    private readonly string _promptTemplate;

    private static readonly string[] IntentNames = Enum.GetNames<ChatIntent>();

    public IntentClassifier(ILlmClient llm)
    {
        _llm = llm;
        _promptTemplate = LoadPromptTemplate();
    }

    public async Task<List<ChatIntent>> ClassifyAsync(string userMessage, CancellationToken ct = default)
    {
        var prompt = _promptTemplate
            .Replace("{{USER_MESSAGE}}", userMessage)
            .Replace("{{INTENT_LIST}}", string.Join(", ", IntentNames));

        var response = await _llm.CompleteAsync(prompt, ct);
        return ParseIntents(response);
    }

    private static List<ChatIntent> ParseIntents(string response)
    {
        try
        {
            var trimmed = response.Trim().Trim('`');
            if (trimmed.StartsWith("json", StringComparison.OrdinalIgnoreCase))
                trimmed = trimmed[4..].Trim();

            var names = JsonSerializer.Deserialize<List<string>>(trimmed) ?? [];
            return names
                .Where(n => Enum.TryParse<ChatIntent>(n, true, out _))
                .Select(n => Enum.Parse<ChatIntent>(n, true))
                .Distinct()
                .ToList();
        }
        catch
        {
            // If classification fails, fall back to a broad default
            return [ChatIntent.Standings, ChatIntent.MatchResults];
        }
    }

    private static string LoadPromptTemplate()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Prompts", "intent_classifier.txt");
        return File.Exists(path) ? File.ReadAllText(path) : FallbackTemplate;
    }

    private const string FallbackTemplate = """
        You are a classifier for a soccer World Championship assistant.
        Given a user question, return ONLY a JSON array of relevant data categories from this list: {{INTENT_LIST}}
        Return only the JSON array, nothing else.

        User question: {{USER_MESSAGE}}
        """;
}

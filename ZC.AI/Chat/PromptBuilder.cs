using System.Text;
using Microsoft.Extensions.Options;
using ZC.AI.Chat.Models;
using ZC.AI.Options;

namespace ZC.AI.Chat;

public class PromptBuilder
{
    private readonly string _systemPrompt;

    public PromptBuilder(IOptions<AiOptions> options)
    {
        _systemPrompt = LoadSystemPrompt(options.Value.Season);
    }

    public string Build(string context, List<ChatMessage> history, string userMessage)
    {
        var sb = new StringBuilder();

        sb.AppendLine(_systemPrompt);
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(context))
        {
            sb.AppendLine("=== TOURNAMENT DATA ===");
            sb.AppendLine(context);
            sb.AppendLine("=== END TOURNAMENT DATA ===");
            sb.AppendLine();
        }

        if (history.Count > 0)
        {
            sb.AppendLine("=== CONVERSATION HISTORY ===");
            foreach (var message in history)
            {
                var label = message.Role == MessageRole.User ? "User" : "Assistant";
                sb.AppendLine($"{label}: {message.Content}");
            }
            sb.AppendLine("=== END HISTORY ===");
            sb.AppendLine();
        }

        sb.AppendLine($"User: {userMessage}");
        sb.Append("Assistant:");

        return sb.ToString();
    }

    private static string LoadSystemPrompt(int season)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Prompts", "chat_assistant.txt");
        var template = File.Exists(path) ? File.ReadAllText(path) : FallbackPrompt;
        return template.Replace("{season}", season.ToString());
    }

    private const string FallbackPrompt = """
        You are a helpful assistant for the {season} FIFA World Championship betting app.
        Answer questions using ONLY the tournament data provided. Be concise and friendly.
        If the data needed to answer is not provided, say so clearly — never invent statistics.
        """;
}

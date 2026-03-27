using System.Text;
using ZC.AI.Chat.Models;

namespace ZC.AI.Chat;

public class PromptBuilder
{
    private readonly string _systemPrompt;

    public PromptBuilder()
    {
        _systemPrompt = LoadSystemPrompt();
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

    private static string LoadSystemPrompt()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Prompts", "chat_assistant.txt");
        return File.Exists(path) ? File.ReadAllText(path) : FallbackPrompt;
    }

    private const string FallbackPrompt = """
        You are a helpful assistant for the 2026 FIFA World Championship betting app.
        Answer questions using ONLY the tournament data provided. Be concise and friendly.
        If the data needed to answer is not provided, say so clearly — never invent statistics.
        """;
}

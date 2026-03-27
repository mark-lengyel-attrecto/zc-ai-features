using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZC.AI;
using ZC.AI.Abstractions;
using ZC.AI.Chat;
using ZC.AI.Playground.Stubs;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.local.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();
services.AddZcAiServices(config);

// Playground stubs — the backend will provide real implementations of these two interfaces
services.AddScoped<IChatHistoryRepository, InMemoryChatHistoryRepository>();
services.AddScoped<IFootballApiClient, StubFootballApiClient>();

var provider = services.BuildServiceProvider();
var chatService = provider.GetRequiredService<ChatService>();
var sessionId = Guid.NewGuid();

Console.WriteLine("ZC AI Chat Playground");
Console.WriteLine("Type your question and press Enter. Ctrl+C to exit.");
Console.WriteLine(new string('-', 50));

while (true)
{
    Console.Write("\nYou: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    Console.Write("AI:  ");

    try
    {
        await foreach (var chunk in chatService.HandleAsync(sessionId, input))
            Console.Write(chunk);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[Error] {ex.Message}");
    }

    Console.WriteLine();
}

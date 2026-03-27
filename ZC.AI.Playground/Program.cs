using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZC.AI;
using ZC.AI.Abstractions;
using ZC.AI.Chat;
using ZC.AI.Playground.Football;
using ZC.AI.Playground.Stubs;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.local.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();
services.AddLogging(b => b
    .AddSimpleConsole(o => { o.SingleLine = true; o.TimestampFormat = "HH:mm:ss "; })
    .AddFilter("System.Net.Http.HttpClient", LogLevel.Warning));
services.AddZcAiServices(config);
services.AddScoped<IChatHistoryRepository, InMemoryChatHistoryRepository>();

var footballApiKey = config["FootballApiKey"];
if (!string.IsNullOrWhiteSpace(footballApiKey))
{
    services.AddHttpClient<FootballApiClient>(client =>
    {
        client.BaseAddress = new Uri("https://v3.football.api-sports.io/");
        client.DefaultRequestHeaders.Add("x-apisports-key", footballApiKey);
    });
    services.AddScoped<IFootballApiClient>(sp => sp.GetRequiredService<FootballApiClient>());
    Console.WriteLine("[Football] Using real api-football client.");
}
else
{
    services.AddScoped<IFootballApiClient, StubFootballApiClient>();
    Console.WriteLine("[Football] No FootballApiKey found — using stub data.");
}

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

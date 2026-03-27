using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZC.AI.Abstractions;
using ZC.AI.Chat;
using ZC.AI.Options;
using ZC.AI.Shared;

namespace ZC.AI;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all ZC.AI services into the DI container.
    ///
    /// The consuming application MUST also register:
    ///   - IChatHistoryRepository  (backed by the app's database)
    ///   - IFootballApiClient      (backed by the app's api-football HTTP client)
    /// </summary>
    public static IServiceCollection AddZcAiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AiOptions>(configuration.GetSection(AiOptions.Section));
        services.AddMemoryCache();

        services.AddSingleton<ILlmClient, AnthropicLlmClient>();
        services.AddScoped<IIntentClassifier, IntentClassifier>();
        services.AddScoped<IFootballContextService, FootballContextService>();
        services.AddScoped<PromptBuilder>();
        services.AddScoped<ChatService>();

        return services;
    }
}

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using ZC.AI.Abstractions;
using ZC.AI.Chat.Models;
using ZC.AI.Options;

namespace ZC.AI.Shared;

public class FootballContextService : IFootballContextService
{
    private readonly IFootballApiClient _apiClient;
    private readonly IMemoryCache _cache;
    private readonly AiOptions _options;

    public FootballContextService(
        IFootballApiClient apiClient,
        IMemoryCache cache,
        IOptions<AiOptions> options)
    {
        _apiClient = apiClient;
        _cache = cache;
        _options = options.Value;
    }

    public async Task<string> GetContextAsync(List<ChatIntent> intents, CancellationToken ct = default)
    {
        var sections = await Task.WhenAll(intents.Distinct().Select(i => FetchSectionAsync(i, ct)));
        return string.Join("\n\n", sections.Where(s => !string.IsNullOrWhiteSpace(s)));
    }

    private Task<string> FetchSectionAsync(ChatIntent intent, CancellationToken ct) => intent switch
    {
        ChatIntent.TopScorers => GetCachedAsync(
            "top_scorers",
            () => _apiClient.GetTopScorersAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.TopScorersTtlMinutes)),

        ChatIntent.Standings or ChatIntent.GroupStandings => GetCachedAsync(
            "standings",
            () => _apiClient.GetStandingsAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.StandingsTtlMinutes)),

        ChatIntent.MatchResults => GetCachedAsync(
            "match_results",
            () => _apiClient.GetMatchResultsAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.MatchResultsTtlMinutes)),

        ChatIntent.Schedule => GetCachedAsync(
            "schedule",
            () => _apiClient.GetUpcomingFixturesAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.ScheduleTtlMinutes)),

        ChatIntent.TournamentFinal => GetCachedAsync(
            "final",
            () => _apiClient.GetFinalAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.MatchResultsTtlMinutes)),

        ChatIntent.SemiFinals => GetCachedAsync(
            "semi_finals",
            () => _apiClient.GetSemiFinalsAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.MatchResultsTtlMinutes)),

        ChatIntent.QuarterFinals => GetCachedAsync(
            "quarter_finals",
            () => _apiClient.GetQuarterFinalsAsync(_options.Season, _options.LeagueId, ct),
            TimeSpan.FromMinutes(_options.Cache.MatchResultsTtlMinutes)),

        // TeamForm and PlayerStats require entity extraction (team/player name → ID).
        // These will be extended once natural language entity resolution is added.
        ChatIntent.TeamForm or ChatIntent.PlayerStats => Task.FromResult(string.Empty),

        _ => Task.FromResult(string.Empty)
    };

    private async Task<string> GetCachedAsync(string key, Func<Task<string>> fetch, TimeSpan ttl)
    {
        if (_cache.TryGetValue(key, out string? cached) && cached != null)
            return cached;

        var result = await fetch();
        _cache.Set(key, result, ttl);
        return result;
    }
}

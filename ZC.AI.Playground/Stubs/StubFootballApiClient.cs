using ZC.AI.Abstractions;

namespace ZC.AI.Playground.Stubs;

/// <summary>
/// Returns hardcoded data so the Playground works without a real api-football key.
/// Replace with real fixture data files in StubData/ as the tournament progresses.
/// </summary>
public class StubFootballApiClient : IFootballApiClient
{
    private readonly string _dataPath = Path.Combine(AppContext.BaseDirectory, "StubData");

    public Task<string> GetTopScorersAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("top_scorers.txt", """
            TOP SCORERS - 2026 World Cup
            1. Kylian Mbappé (France) — 6 goals
            2. Harry Kane (England) — 5 goals
            3. Vinicius Jr. (Brazil) — 4 goals
            4. Erling Haaland (Norway) — 4 goals
            5. Lamine Yamal (Spain) — 3 goals
            """);

    public Task<string> GetStandingsAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("standings.txt", """
            STANDINGS - Group Stage
            Group A: USA (6pts), Mexico (4pts), Poland (1pt), Saudi Arabia (0pts)
            Group B: France (9pts), England (6pts), Morocco (3pts), Japan (0pts)
            Group C: Brazil (7pts), Germany (4pts), Colombia (3pts), Serbia (1pt)
            """);

    public Task<string> GetTeamFormAsync(int teamId, int season, int leagueId, CancellationToken ct = default)
        => Task.FromResult($"[Stub] Team {teamId} recent form: W W D W L");

    public Task<string> GetMatchResultsAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("match_results.txt", """
            RECENT RESULTS
            France 3-1 Morocco
            England 2-0 Japan
            USA 1-1 Mexico
            Brazil 2-0 Serbia
            Germany 1-0 Colombia
            """);

    public Task<string> GetUpcomingFixturesAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("schedule.txt", """
            UPCOMING FIXTURES
            2026-07-10: France vs England (Semi-final)
            2026-07-10: Brazil vs Germany (Semi-final)
            2026-07-14: Final (TBD)
            """);

    public Task<string> GetGroupStandingsAsync(int season, int leagueId, string group, CancellationToken ct = default)
        => GetStandingsAsync(season, leagueId, ct);

    public Task<string> GetFinalAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("final.txt", "[Stub] Final: TBD");

    public Task<string> GetSemiFinalsAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("semi_finals.txt", "[Stub] Semi-finals: TBD");

    public Task<string> GetQuarterFinalsAsync(int season, int leagueId, CancellationToken ct = default)
        => ReadOrDefault("quarter_finals.txt", "[Stub] Quarter-finals: TBD");

    private Task<string> ReadOrDefault(string fileName, string fallback)
    {
        var path = Path.Combine(_dataPath, fileName);
        return Task.FromResult(File.Exists(path) ? File.ReadAllText(path) : fallback);
    }
}

using System.Text;
using System.Text.Json;
using ZC.AI.Abstractions;

namespace ZC.AI.Playground.Football;

/// <summary>
/// Real api-football client for use in the Playground.
/// The backend provides its own implementation — this one is Playground-only.
/// </summary>
public class FootballApiClient(HttpClient _http) : IFootballApiClient
{
    public async Task<string> GetTopScorersAsync(int season, int leagueId, CancellationToken ct = default)
    {
        var json = await GetAsync($"players/topscorers?league={leagueId}&season={season}", ct);
        if (json is null) return string.Empty;
        var response = json.Value.GetProperty("response");

        var sb = new StringBuilder();
        var firstEntry = response.EnumerateArray().FirstOrDefault();
        var leagueName = firstEntry.ValueKind != JsonValueKind.Undefined
            ? firstEntry.GetProperty("statistics")[0].GetProperty("league").GetProperty("name").GetString()
            : leagueId.ToString();
        sb.AppendLine($"TOP SCORERS — {leagueName}, Season {season}");
        int rank = 1;
        foreach (var entry in response.EnumerateArray())
        {
            var player = entry.GetProperty("player");
            var stats = entry.GetProperty("statistics")[0];
            var name = player.GetProperty("name").GetString();
            var team = stats.GetProperty("team").GetProperty("name").GetString();
            var goals = stats.GetProperty("goals").GetProperty("total").GetInt32();
            sb.AppendLine($"{rank++}. {name} ({team}) — {goals} goals");
        }

        return sb.ToString();
    }

    public async Task<string> GetStandingsAsync(int season, int leagueId, CancellationToken ct = default)
    {
        var json = await GetAsync($"standings?league={leagueId}&season={season}", ct);
        if (json is null) return string.Empty;
        var league = json.Value.GetProperty("response")[0].GetProperty("league");
        var standings = league.GetProperty("standings");
        var leagueName = league.GetProperty("name").GetString();

        var sb = new StringBuilder();
        sb.AppendLine($"STANDINGS — {leagueName}, Season {season}");
        foreach (var group in standings.EnumerateArray())
        {
            foreach (var team in group.EnumerateArray())
            {
                var name = team.GetProperty("team").GetProperty("name").GetString();
                var pts = team.GetProperty("points").GetInt32();
                var rank = team.GetProperty("rank").GetInt32();
                var groupName = team.TryGetProperty("group", out var g) ? g.GetString() : null;
                var prefix = groupName is not null ? $"[{groupName}] " : string.Empty;
                sb.AppendLine($"{prefix}{rank}. {name} — {pts} pts");
            }
        }
        return sb.ToString();
    }

    public async Task<string> GetGroupStandingsAsync(int season, int leagueId, string group, CancellationToken ct = default)
    {
        var json = await GetAsync($"standings?league={leagueId}&season={season}", ct);
        if (json is null) return string.Empty;
        var league = json.Value.GetProperty("response")[0].GetProperty("league");
        var standings = league.GetProperty("standings");
        var leagueName = league.GetProperty("name").GetString();

        var sb = new StringBuilder();
        sb.AppendLine($"STANDINGS — {leagueName}, {group}");
        foreach (var groupArr in standings.EnumerateArray())
        {
            foreach (var team in groupArr.EnumerateArray())
            {
                if (team.TryGetProperty("group", out var g) && g.GetString() != group) continue;
                var name = team.GetProperty("team").GetProperty("name").GetString();
                var pts = team.GetProperty("points").GetInt32();
                var rank = team.GetProperty("rank").GetInt32();
                sb.AppendLine($"{rank}. {name} — {pts} pts");
            }
        }
        return sb.ToString();
    }

    public async Task<string> GetTeamFormAsync(int teamId, int season, int leagueId, CancellationToken ct = default)
    {
        var json = await GetAsync($"teams/statistics?league={leagueId}&season={season}&team={teamId}", ct);
        if (json is null) return string.Empty;
        var stats = json.Value.GetProperty("response");
        var teamName = stats.GetProperty("team").GetProperty("name").GetString();
        var leagueName = stats.GetProperty("league").GetProperty("name").GetString();
        var form = stats.GetProperty("form").GetString();
        var played = stats.GetProperty("fixtures").GetProperty("played").GetProperty("total").GetInt32();
        var wins = stats.GetProperty("fixtures").GetProperty("wins").GetProperty("total").GetInt32();
        var draws = stats.GetProperty("fixtures").GetProperty("draws").GetProperty("total").GetInt32();
        var losses = stats.GetProperty("fixtures").GetProperty("loses").GetProperty("total").GetInt32();

        return $"{teamName} ({leagueName}) — Played {played}: {wins}W {draws}D {losses}L | Recent form: {form}";
    }

    public async Task<string> GetMatchResultsAsync(int season, int leagueId, CancellationToken ct = default)
    {
        var json = await GetAsync($"fixtures?league={leagueId}&season={season}&status=FT", ct);
        if (json is null) return string.Empty;
        var fixtures = json.Value.GetProperty("response");
        var leagueName = fixtures.EnumerateArray().FirstOrDefault().GetProperty("league").GetProperty("name").GetString() ?? leagueId.ToString();
        return FormatFixtures($"RECENT RESULTS — {leagueName}", fixtures);
    }

    public async Task<string> GetUpcomingFixturesAsync(int season, int leagueId, CancellationToken ct = default)
    {
        var json = await GetAsync($"fixtures?league={leagueId}&season={season}&status=NS&next=20", ct);
        if (json is null) return string.Empty;
        var fixtures = json.Value.GetProperty("response");
        var leagueName = fixtures.EnumerateArray().FirstOrDefault().GetProperty("league").GetProperty("name").GetString() ?? leagueId.ToString();
        return FormatFixtures($"UPCOMING FIXTURES — {leagueName}", fixtures);
    }

    public Task<string> GetFinalAsync(int season, int leagueId, CancellationToken ct = default)
        => GetFixturesByRoundAsync(season, leagueId, "Final", ct);

    public Task<string> GetSemiFinalsAsync(int season, int leagueId, CancellationToken ct = default)
        => GetFixturesByRoundAsync(season, leagueId, "Semi-finals", ct);

    public Task<string> GetQuarterFinalsAsync(int season, int leagueId, CancellationToken ct = default)
        => GetFixturesByRoundAsync(season, leagueId, "Quarter-finals", ct);

    private async Task<string> GetFixturesByRoundAsync(int season, int leagueId, string round, CancellationToken ct)
    {
        var json = await GetAsync($"fixtures?league={leagueId}&season={season}&round={Uri.EscapeDataString(round)}", ct);
        if (json is null) return string.Empty;
        var fixtures = json.Value.GetProperty("response");
        var leagueName = fixtures.EnumerateArray().FirstOrDefault().GetProperty("league").GetProperty("name").GetString() ?? leagueId.ToString();
        return FormatFixtures($"{round.ToUpperInvariant()} — {leagueName}", fixtures);
    }

    private static string FormatFixtures(string header, JsonElement fixtures)
    {
        var sb = new StringBuilder();
        sb.AppendLine(header);
        foreach (var f in fixtures.EnumerateArray())
        {
            var date = f.GetProperty("fixture").GetProperty("date").GetString()?[..10];
            var home = f.GetProperty("teams").GetProperty("home").GetProperty("name").GetString();
            var away = f.GetProperty("teams").GetProperty("away").GetProperty("name").GetString();
            var goals = f.GetProperty("goals");
            var hg = goals.GetProperty("home");
            var ag = goals.GetProperty("away");
            var score = hg.ValueKind == JsonValueKind.Null ? "vs" : $"{hg.GetInt32()}-{ag.GetInt32()}";
            sb.AppendLine($"{date}: {home} {score} {away}");
        }
        return sb.ToString();
    }

    private async Task<JsonElement?> GetAsync(string path, CancellationToken ct)
    {
        var response = await _http.GetAsync(path, ct);
        response.EnsureSuccessStatusCode();
        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var root = doc.RootElement.Clone();
        if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
        {
            foreach (var _ in errors.EnumerateObject()) return null;
        }
        return root;
    }
}

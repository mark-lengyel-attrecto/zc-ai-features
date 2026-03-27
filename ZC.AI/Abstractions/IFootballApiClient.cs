namespace ZC.AI.Abstractions;

/// <summary>
/// Abstraction over api-football HTTP calls.
/// Implemented by the Backend (or by stubs in the Playground/Tests).
/// Each method returns pre-formatted plain text ready to be injected into a prompt.
/// </summary>
public interface IFootballApiClient
{
    Task<string> GetTopScorersAsync(int season, int leagueId, CancellationToken ct = default);
    Task<string> GetStandingsAsync(int season, int leagueId, CancellationToken ct = default);
    Task<string> GetTeamFormAsync(int teamId, int season, int leagueId, CancellationToken ct = default);
    Task<string> GetMatchResultsAsync(int season, int leagueId, CancellationToken ct = default);
    Task<string> GetUpcomingFixturesAsync(int season, int leagueId, CancellationToken ct = default);
    Task<string> GetGroupStandingsAsync(int season, int leagueId, string group, CancellationToken ct = default);
    Task<string> GetFinalAsync(int season, int leagueId, CancellationToken ct = default);
    Task<string> GetSemiFinalsAsync(int season, int leagueId, CancellationToken ct = default);
    Task<string> GetQuarterFinalsAsync(int season, int leagueId, CancellationToken ct = default);
}

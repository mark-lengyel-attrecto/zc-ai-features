namespace ZC.AI.Options;

public class AiOptions
{
    public const string Section = "AI";

    public bool Enabled { get; set; } = true;
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "claude-sonnet-4-6";
    public int MaxTokens { get; set; } = 2048;
    public int MaxHistoryTurns { get; set; } = 10;
    public int LeagueId { get; set; } = 1; // World Cup league ID in api-football
    public int Season { get; set; } = 2026;
    public CacheOptions Cache { get; set; } = new();
}

public class CacheOptions
{
    public int TopScorersTtlMinutes { get; set; } = 30;
    public int StandingsTtlMinutes { get; set; } = 30;
    public int MatchResultsTtlMinutes { get; set; } = 10;
    public int ScheduleTtlMinutes { get; set; } = 120;
    public int TeamFormTtlMinutes { get; set; } = 60;
}

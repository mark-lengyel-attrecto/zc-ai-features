# ZC.AI — World Championship Chat AI

Standalone AI feature library for the ZC (World Championship) betting app.
Built as an isolated .NET class library that will be plugged into the main .NET backend when ready.

## Project Layout

```
ZC.AI/               Class library — the only project that ships to the backend
ZC.AI.Playground/    Console app for iterating on prompts without running the backend
ZC.AI.Tests/         Unit tests — all run without real API keys or network calls
```

## What This Does

Implements the **Chat Assistant** feature: users ask natural-language questions about the
tournament ("who scored the most goals?", "how is Germany doing?") and get grounded answers
backed by live data from api-football.

Flow per request:
1. **IntentClassifier** — LLM call that maps the question to a fixed set of data categories
2. **FootballContextService** — fetches relevant api-football data and formats it as plain text
3. **PromptBuilder** — assembles system prompt + context + conversation history into a single prompt
4. **AnthropicLlmClient** — streams the final answer from Claude

## Key Design Rules

- `ILlmClient`, `IFootballApiClient`, and `IChatHistoryRepository` are the seams.
  - `ILlmClient` is implemented here (`AnthropicLlmClient`)
  - `IFootballApiClient` and `IChatHistoryRepository` are **not** implemented here — the backend provides real ones, the Playground uses stubs
- The LLM never decides which API endpoints to call. It only classifies intent from a fixed enum (`ChatIntent`).
- All api-football results are formatted as plain text before being passed to the LLM — never raw JSON.
- Cache is in-memory (`IMemoryCache`). TTLs are configured per intent type in `AiOptions`.
- `FootballApiClient` in the Playground is **not** the backend's implementation — it is Playground-only and uses api-football v3 directly (`https://v3.football.api-sports.io`). The api-football free tier restricts access to certain seasons and endpoints (e.g. `last=N` on fixtures is paid). Knockout round fixtures must be fetched by `round` name (`Final`, `Semi-finals`, `Quarter-finals`) rather than by recency.

## Running the Playground

```bash
# Set your API key in ZC.AI.Playground/appsettings.json (never commit this)
dotnet run --project ZC.AI.Playground
```

The Playground switches between two `IFootballApiClient` implementations at startup:
- **No `FootballApiKey`** → `StubFootballApiClient` (hardcoded/file-based data, no API key needed)
- **`FootballApiKey` present** → `FootballApiClient` (live api-football v3 calls)

Set keys in `ZC.AI.Playground/appsettings.local.json` (gitignored):
```json
{
  "FootballApiKey": "...",
  "AI": { "ApiKey": "...", "Season": 2022 }
}
```

Replace stub data in `ZC.AI.Playground/StubData/` with real fixture files as the tournament progresses.
Stub files: `top_scorers.txt`, `standings.txt`, `match_results.txt`, `schedule.txt`, `final.txt`, `semi_finals.txt`, `quarter_finals.txt`.

## Running Tests

```bash
dotnet test ZC.AI.Tests
```

Tests use `FakeLlmClient` and `FakeFootballContextService` — no network calls, no API keys needed.

## Integrating into the Backend

1. Add a project reference to `ZC.AI.csproj` (or publish as a NuGet package)
2. Register the real implementations of the two missing interfaces:
   ```csharp
   services.AddScoped<IChatHistoryRepository, SqlChatHistoryRepository>();
   services.AddScoped<IFootballApiClient, FootballApiClient>(); // already exists in backend
   ```
3. Call the extension method:
   ```csharp
   if (configuration.GetValue<bool>("AI:Enabled"))
       services.AddZcAiServices(configuration);
   ```
4. Inject `ChatService` into a controller and stream via SSE

## Configuration

All options live under the `"AI"` key in `appsettings.json`. See `AiOptions.cs` for the full schema.
The `FootballApiKey` lives at the root (not under `"AI"`).
**Never commit API keys.** Use `appsettings.local.json` (gitignored) or environment variables.

## Planned Features (not yet implemented)

- `BettingAnalyticsService` — AI narrative over user bet history (DB-only, no api-football)
- `MatchSummaryService` — summarise a completed match in 2–3 paragraphs (cached by match ID)
- `MatchPredictorService` — experimental pre-match prediction (post-MVP, behind a feature flag)

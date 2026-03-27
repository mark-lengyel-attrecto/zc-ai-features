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

## Running the Playground

```bash
# Set your API key in ZC.AI.Playground/appsettings.json (never commit this)
dotnet run --project ZC.AI.Playground
```

The Playground uses `StubFootballApiClient` (hardcoded data) so no api-football key is needed.
Replace stub data in `ZC.AI.Playground/StubData/` with real fixture files as the tournament progresses.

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
**Never commit API keys.** Use environment variables or user secrets.

## Planned Features (not yet implemented)

- `BettingAnalyticsService` — AI narrative over user bet history (DB-only, no api-football)
- `MatchSummaryService` — summarise a completed match in 2–3 paragraphs (cached by match ID)
- `MatchPredictorService` — experimental pre-match prediction (post-MVP, behind a feature flag)

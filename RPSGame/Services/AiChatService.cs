using System.Net.Http.Json;
using System.Text.Json;
using RpsGame.Models;

namespace RpsGame.Services;

public sealed class AiChatService(
    HttpClient httpClient,
    IConfiguration configuration,
    GameRulesService rulesService,
    ILogger<AiChatService> logger)
{
    public async Task<ChatResponse> AskAsync(ChatRequest request, CancellationToken ct = default)
    {
        var moves = request.Moves.Count >= 3 && request.Moves.Count % 2 == 1
            ? request.Moves
            : GameRulesService.DefaultMoves.ToList();

        string summary = rulesService.BuildMatchupSummary(moves);
        string? apiKey = configuration["GEMINI_API_KEY"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return new ChatResponse(
                BuildDeterministicFallback(request.Question, moves, summary),
                "deterministic-fallback"
            );
        }

        string model = configuration["Gemini:Model"] ?? "gemini-3.5-flash-lite";
        string baseUrl = configuration["Gemini:BaseUrl"] ?? "https://generativelanguage.googleapis.com/v1beta/models/";
        string endpoint = $"{baseUrl.TrimEnd('/')}/{model}:generateContent";

        string systemPrompt = $"""
            You are the AI help assistant for a cyclic nontransitive Rock-Paper-Scissors web game.
            Active moves in cyclic order: [{string.Join(", ", moves)}].
            Exact ruleset:
            {summary}

            Last round context: {request.LastRoundSummary ?? "None"}.

            Instructions:
            - Answer natural-language matchup questions strictly using the ruleset above.
            - For strategy questions, explain that uniform random play is the Nash equilibrium in a fair symmetric cyclic game, and mention HMAC commit-reveal verification.
            - Keep answers concise and accurate.
            """;

        var payload = new
        {
            system_instruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = request.Question } } }
            },
            generationConfig = new { temperature = 0.3, maxOutputTokens = 300 }
        };

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, endpoint);
            req.Headers.Add("x-goog-api-key", apiKey);
            req.Content = JsonContent.Create(payload);

            using var resp = await httpClient.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode)
            {
                logger.LogWarning("Gemini API returned {StatusCode}", resp.StatusCode);
                return new ChatResponse(
                    BuildDeterministicFallback(request.Question, moves, summary),
                    "deterministic-fallback"
                );
            }

            using var doc = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            string? text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new ChatResponse(
                string.IsNullOrWhiteSpace(text) ? BuildDeterministicFallback(request.Question, moves, summary) : text.Trim(),
                "gemini"
            );
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "AI chat request failed; falling back to deterministic ruleset.");
            return new ChatResponse(
                BuildDeterministicFallback(request.Question, moves, summary),
                "deterministic-fallback"
            );
        }
    }

    private static string BuildDeterministicFallback(string question, IReadOnlyList<string> moves, string summary) =>
        $"(AI key not configured on server — showing exact active ruleset for '{question}'):\n{summary}\nStrategy: Choose uniformly at random (Nash equilibrium) and verify each round with HMAC.";
}

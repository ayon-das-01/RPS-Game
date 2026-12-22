using System.Collections.Concurrent;
using System.Security.Cryptography;
using RpsGame.Models;
using RpsGame.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<GameRulesService>();
builder.Services.AddSingleton<HmacService>();
builder.Services.AddSingleton<MoveNameService>();
builder.Services.AddHttpClient<AiChatService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var pendingRounds = new ConcurrentDictionary<string, PendingRound>();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/moves/generate", (MoveGenerationRequest req, MoveNameService names, GameRulesService rules) =>
{
    if (req.Count < 3 || req.Count % 2 == 0)
        return Results.BadRequest(new { error = "Count must be an odd integer >= 3." });

    return Results.Ok(new MoveGenerationResponse(names.GenerateUniqueNames(req.Count, req.ExistingMoves)));
});

app.MapPost("/api/round/commit", (MoveValidationRequest req, GameRulesService rules, HmacService hmac) =>
{
    var error = rules.ValidateMoves(req.Moves);
    if (error is not null)
        return Results.BadRequest(new { error });

    int computerMoveIndex = RandomNumberGenerator.GetInt32(req.Moves.Count);
    string secretKeyHex = hmac.GenerateSecretKeyHex();
    string commitmentHash = hmac.ComputeCommitmentHash(req.Moves, computerMoveIndex, secretKeyHex);
    string roundId = Guid.NewGuid().ToString("N");

    pendingRounds[roundId] = new PendingRound(
        req.Moves.Select(m => m.Trim()).ToList(),
        computerMoveIndex,
        secretKeyHex,
        commitmentHash
    );

    return Results.Ok(new CommitRoundResponse(roundId, commitmentHash, req.Moves.Count));
});

app.MapPost("/api/round/play", (PlayRoundRequest req, GameRulesService rules, HmacService hmac) =>
{
    if (!pendingRounds.TryRemove(req.RoundId, out var round))
        return Results.NotFound(new { error = "Round not found or already revealed." });

    if (req.PlayerMoveIndex < 0 || req.PlayerMoveIndex >= round.Moves.Count)
        return Results.BadRequest(new { error = "Invalid move index." });

    int cmp = rules.Compare(round.Moves.Count, req.PlayerMoveIndex, round.ComputerMoveIndex);
    string outcome = cmp > 0 ? "win" : cmp < 0 ? "lose" : "draw";
    bool isValid = hmac.VerifyCommitment(round.Moves, round.ComputerMoveIndex, round.SecretKeyHex, round.CommitmentHash);

    string playerMove = round.Moves[req.PlayerMoveIndex];
    string computerMove = round.Moves[round.ComputerMoveIndex];
    string reason = outcome switch
    {
        "win" => $"{playerMove} beats {computerMove} in cyclic order.",
        "lose" => $"{computerMove} beats {playerMove} in cyclic order.",
        _ => $"Both players chose {playerMove}."
    };

    return Results.Ok(new RoundResultResponse(
        req.RoundId,
        req.PlayerMoveIndex,
        playerMove,
        round.ComputerMoveIndex,
        computerMove,
        outcome,
        round.SecretKeyHex,
        round.CommitmentHash,
        isValid,
        reason
    ));
});

app.MapPost("/api/round/verify", (VerifyRoundRequest req, GameRulesService rules, HmacService hmac) =>
{
    var error = rules.ValidateMoves(req.Moves);
    if (error is not null)
        return Results.BadRequest(new { error });

    string computed = hmac.ComputeCommitmentHash(req.Moves, req.ComputerMoveIndex, req.SecretKeyHex);
    bool valid = hmac.VerifyCommitment(req.Moves, req.ComputerMoveIndex, req.SecretKeyHex, req.CommitmentHash);
    return Results.Ok(new VerifyRoundResponse(valid, computed));
});

app.MapPost("/api/chat", async (ChatRequest req, AiChatService ai, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(req.Question))
        return Results.BadRequest(new { error = "Question is required." });

    var result = await ai.AskAsync(req, ct);
    return Results.Ok(result);
});

app.Run();

internal sealed record PendingRound(
    List<string> Moves,
    int ComputerMoveIndex,
    string SecretKeyHex,
    string CommitmentHash
);

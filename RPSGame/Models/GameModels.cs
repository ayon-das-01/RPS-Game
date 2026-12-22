namespace RpsGame.Models;

public sealed record MoveValidationRequest(List<string> Moves);

public sealed record MoveGenerationRequest(int Count, List<string>? ExistingMoves = null);

public sealed record MoveGenerationResponse(List<string> Moves);

public sealed record CommitRoundResponse(string RoundId, string CommitmentHash, int MoveCount);

public sealed record PlayRoundRequest(string RoundId, int PlayerMoveIndex);

public sealed record RoundResultResponse(
    string RoundId,
    int PlayerMoveIndex,
    string PlayerMove,
    int ComputerMoveIndex,
    string ComputerMove,
    string Outcome,
    string SecretKeyHex,
    string CommitmentHash,
    bool IsValidCommitment,
    string MatchupReason
);

public sealed record VerifyRoundRequest(
    List<string> Moves,
    int ComputerMoveIndex,
    string SecretKeyHex,
    string CommitmentHash
);

public sealed record VerifyRoundResponse(bool IsValid, string ComputedHash);

public sealed record ChatRequest(string Question, List<string> Moves, string? LastRoundSummary = null);

public sealed record ChatResponse(string Answer, string Source);

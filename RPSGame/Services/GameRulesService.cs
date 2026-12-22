namespace RpsGame.Services;

public sealed class GameRulesService
{
    public static readonly IReadOnlyList<string> DefaultMoves = ["Rock", "Paper", "Scissors"];

    public string? ValidateMoves(IReadOnlyList<string>? moves)
    {
        if (moves is null || moves.Count < 3 || moves.Count % 2 == 0)
            return "Move count must be an odd integer greater than or equal to 3.";

        if (moves.Any(m => string.IsNullOrWhiteSpace(m)))
            return "All moves must have non-empty names.";

        var normalized = moves.Select(m => m.Trim().ToLowerInvariant()).ToList();
        if (normalized.Distinct().Count() != normalized.Count)
            return "Move names must be unique.";

        return null;
    }

    public int HalfSpan(int count) => (count - 1) / 2;

    public int Compare(int count, int playerIndex, int computerIndex)
    {
        if (playerIndex == computerIndex) return 0;

        int k = HalfSpan(count);
        int diff = (computerIndex - playerIndex + count) % count;
        return diff <= k ? 1 : -1;
    }

    public List<string> GetMovesBeatBy(IReadOnlyList<string> moves, int index)
    {
        int n = moves.Count;
        int k = HalfSpan(n);
        return Enumerable.Range(1, k)
            .Select(offset => moves[(index + offset) % n])
            .ToList();
    }

    public List<string> GetMovesThatBeat(IReadOnlyList<string> moves, int index)
    {
        int n = moves.Count;
        int k = HalfSpan(n);
        return Enumerable.Range(1, k)
            .Select(offset => moves[(index - offset + n) % n])
            .ToList();
    }

    public string BuildMatchupSummary(IReadOnlyList<string> moves)
    {
        var lines = new List<string>();
        for (int i = 0; i < moves.Count; i++)
        {
            var beats = GetMovesBeatBy(moves, i);
            var losesTo = GetMovesThatBeat(moves, i);
            lines.Add($"- {moves[i]}: beats [{string.Join(", ", beats)}]; loses to [{string.Join(", ", losesTo)}]");
        }
        return string.Join(Environment.NewLine, lines);
    }
}

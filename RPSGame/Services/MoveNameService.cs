using System.Security.Cryptography;

namespace RpsGame.Services;

public sealed class MoveNameService
{
    private static readonly string[] Pool =
    [
        "Osiris", "Fire", "Borg", "Frost", "Volt", "Vortex", "Titan", "Mirage",
        "Obsidian", "Solaris", "Echo", "Hydra", "Quasar", "Aegis", "Specter",
        "Cinder", "Chronos", "Nova", "Zephyr", "Golem", "Prism", "Venom", "Atlas",
        "Pulse", "Rift", "Basilisk", "Ember", " Zenith", "Krakens", "Nimbus"
    ];

    public List<string> GenerateUniqueNames(int count, IReadOnlyList<string>? existingMoves = null)
    {
        var used = new HashSet<string>(
            (existingMoves ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()),
            StringComparer.OrdinalIgnoreCase);

        var candidates = Pool.Select(p => p.Trim()).OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue)).ToList();
        var result = new List<string>(count);

        foreach (var name in candidates)
        {
            if (result.Count == count) break;
            if (used.Add(name))
                result.Add(name);
        }

        int suffix = 1;
        while (result.Count < count)
        {
            string fallback = $"Element{suffix++}";
            if (used.Add(fallback))
                result.Add(fallback);
        }

        return result;
    }
}

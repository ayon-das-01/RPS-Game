using System.Security.Cryptography;
using System.Text;

namespace RpsGame.Services;

public sealed class HmacService
{
    public string GenerateSecretKeyHex(int byteLength = 32)
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public string ComputeCommitmentHash(IReadOnlyList<string> moves, int computerMoveIndex, string secretKeyHex)
    {
        string payload = $"{computerMoveIndex}:{string.Join("|", moves.Select(m => m.Trim()))}";
        byte[] keyBytes = Convert.FromHexString(secretKeyHex);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

        byte[] hash = HMACSHA256.HashData(keyBytes, payloadBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public bool VerifyCommitment(
        IReadOnlyList<string> moves,
        int computerMoveIndex,
        string secretKeyHex,
        string expectedHashHex)
    {
        try
        {
            string actual = ComputeCommitmentHash(moves, computerMoveIndex, secretKeyHex);
            byte[] a = Encoding.UTF8.GetBytes(actual.ToLowerInvariant());
            byte[] b = Encoding.UTF8.GetBytes(expectedHashHex.Trim().ToLowerInvariant());
            return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
        }
        catch
        {
            return false;
        }
    }
}

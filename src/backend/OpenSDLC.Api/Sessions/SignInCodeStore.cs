using System.Security.Cryptography;
using System.Text;

namespace OpenSDLC.Api.Sessions;

/// <summary>Keeps the one-time code of the newest sign-in link in memory. A new code replaces the one before it.</summary>
internal sealed class SignInCodeStore(TimeProvider clock)
{
    /// <summary>Hexadecimal digits, so 256 random bits.</summary>
    private const int Length = 64;

    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(2);

    private StoredSignInCode? _open;

    public string Create()
    {
        var code = RandomNumberGenerator.GetHexString(Length, lowercase: true);
        Volatile.Write(ref _open, new StoredSignInCode(Encoding.UTF8.GetBytes(code), clock.GetUtcNow() + Lifetime));
        return code;
    }

    /// <summary>Accepts a code once, also when two requests bring it at the same moment.</summary>
    public bool TryUse(string given)
    {
        var open = Volatile.Read(ref _open);

        return open is not null
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given), open.Value)
            && clock.GetUtcNow() < open.ExpiresAt
            && Interlocked.CompareExchange(ref _open, null, open) == open;
    }
}

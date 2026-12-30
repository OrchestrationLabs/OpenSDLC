using Microsoft.AspNetCore.RateLimiting;

namespace OpenSDLC.Api.Sessions;

/// <summary>Limits how often anyone may try the secret.</summary>
internal static class SignInLimit
{
    public const string Policy = "sign-in";

    private const int Attempts = 5;

    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static void AddSignInLimit(this RateLimiterOptions options) =>
        options.AddFixedWindowLimiter(Policy, limit =>
        {
            limit.PermitLimit = Attempts;
            limit.Window = Window;
        });
}

namespace OpenSDLC.Api.Sessions;

/// <summary>What sign-in logs. It never names the secret, a code, a cookie or a token.</summary>
internal static partial class SessionLog
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "The sign-in secret is in the file {SecretFile}.")]
    public static partial void SecretReady(ILogger logger, string secretFile);
}

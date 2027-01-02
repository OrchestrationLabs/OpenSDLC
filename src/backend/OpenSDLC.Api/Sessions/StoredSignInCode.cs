namespace OpenSDLC.Api.Sessions;

/// <summary>An unused one-time code and the time from which it is refused.</summary>
internal sealed record StoredSignInCode(byte[] Value, DateTimeOffset ExpiresAt);

namespace OpenSDLC.Api.Sessions.Requests;

/// <summary>Body of a sign-in. It is the only place where the secret travels.</summary>
public sealed record SignInRequest(string? Secret);

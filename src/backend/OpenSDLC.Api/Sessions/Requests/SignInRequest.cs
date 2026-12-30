namespace OpenSDLC.Api.Sessions.Requests;

/// <summary>Body of a sign-in: the secret of this installation, or the code of a one-time link.</summary>
public sealed record SignInRequest(string? Secret, string? Code);

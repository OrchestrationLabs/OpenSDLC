namespace OpenSDLC.Api.Sessions.Requests;

/// <summary>Body of a request for a one-time link. The secret proves who asks.</summary>
public sealed record SignInLinkRequest(string? Secret);

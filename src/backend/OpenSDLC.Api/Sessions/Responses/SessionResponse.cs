namespace OpenSDLC.Api.Sessions.Responses;

/// <summary>The open session. Every write sends its CSRF token in the header <see cref="SessionEndpoints.CsrfHeader"/>.</summary>
public sealed record SessionResponse(string CsrfToken);

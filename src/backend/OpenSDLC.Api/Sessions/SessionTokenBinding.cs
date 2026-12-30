using Microsoft.AspNetCore.Antiforgery;

namespace OpenSDLC.Api.Sessions;

/// <summary>Ties each CSRF token to the session it was issued for, so that it ends with that session.</summary>
internal sealed class SessionTokenBinding : IAntiforgeryAdditionalDataProvider
{
    public string GetAdditionalData(HttpContext context) => context.User.FindSessionId() ?? string.Empty;

    public bool ValidateAdditionalData(HttpContext context, string additionalData) =>
        string.Equals(additionalData, GetAdditionalData(context), StringComparison.Ordinal);
}

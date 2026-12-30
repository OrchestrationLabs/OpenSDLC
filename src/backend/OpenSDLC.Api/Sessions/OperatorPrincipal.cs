using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace OpenSDLC.Api.Sessions;

/// <summary>The one local operator, as the signed-in user of a request.</summary>
internal static class OperatorPrincipal
{
    /// <summary>An installation has one operator, so the id is fixed.</summary>
    private const string LocalOperator = "local-operator";

    /// <summary>Creates the operator with the id of a new session.</summary>
    public static ClaimsPrincipal Create() => new(new ClaimsIdentity(
        [new Claim(ClaimTypes.NameIdentifier, LocalOperator), new Claim(ClaimTypes.Sid, Guid.NewGuid().ToString())],
        CookieAuthenticationDefaults.AuthenticationScheme));

    public static string? FindOperatorId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);

    public static string? FindSessionId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.Sid);
}

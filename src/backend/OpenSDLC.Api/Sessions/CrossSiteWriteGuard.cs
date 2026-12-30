using Microsoft.AspNetCore.Antiforgery;
using Microsoft.Net.Http.Headers;

namespace OpenSDLC.Api.Sessions;

/// <summary>
/// Refuses every write that does not come from a page on the API's own origin with a CSRF token.
/// An endpoint that disables antiforgery needs no token, but still the origin.
/// </summary>
internal sealed class CrossSiteWriteGuard(RequestDelegate next, IAntiforgery antiforgery)
{
    public async Task InvokeAsync(HttpContext http)
    {
        if (IsRead(http.Request.Method))
        {
            await next(http);
        }
        else if (!IsFromOwnOrigin(http.Request))
        {
            await RefuseAsync(http, "This request does not come from the OpenSDLC page.");
        }
        else if (NeedsToken(http) && !await antiforgery.IsRequestValidAsync(http))
        {
            await RefuseAsync(http, "This page is out of date. Reload it, then try again.");
        }
        else
        {
            await next(http);
        }
    }

    private static bool IsRead(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);

    /// <summary>A browser sets both headers itself, and the host filter lets only loopback names through.</summary>
    private static bool IsFromOwnOrigin(HttpRequest request) =>
        string.Equals(
            request.Headers[HeaderNames.Origin],
            $"{request.Scheme}://{request.Host}",
            StringComparison.OrdinalIgnoreCase);

    private static bool NeedsToken(HttpContext http) =>
        http.GetEndpoint()?.Metadata.GetMetadata<IAntiforgeryMetadata>() is not { RequiresValidation: false };

    private static Task RefuseAsync(HttpContext http, string detail) =>
        TypedResults.Problem(detail, statusCode: StatusCodes.Status403Forbidden).ExecuteAsync(http);
}

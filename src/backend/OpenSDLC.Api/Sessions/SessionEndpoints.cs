using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Api.Sessions.Requests;
using OpenSDLC.Api.Sessions.Responses;

namespace OpenSDLC.Api.Sessions;

/// <summary>Signs the operator in, gives codes for one-time links, returns the open session and signs out.</summary>
public static class SessionEndpoints
{
    public const string Path = "/session";

    public const string LinkPath = Path + "/link";

    /// <summary>The header in which every write sends the CSRF token.</summary>
    public const string CsrfHeader = "X-CSRF-Token";

    internal static IEndpointRouteBuilder MapSession(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Path, SignInAsync).AllowWithoutSession();
        endpoints.MapPost(LinkPath, CreateLink).AllowWithoutSession();
        endpoints.MapGet(Path, Describe);
        endpoints.MapDelete(Path, (Delegate)SignOutAsync);
        return endpoints;
    }

    /// <summary>Needs no session and so no CSRF token, but keeps the origin check and the limit on attempts.</summary>
    private static void AllowWithoutSession(this RouteHandlerBuilder endpoint) => endpoint
        .AllowAnonymous()
        .DisableAntiforgery()
        .RequireRateLimiting(SignInLimit.Policy)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status429TooManyRequests);

    /// <summary>Opens a session, or returns the one that this browser already has.</summary>
    private static async Task<Results<Ok<SessionResponse>, ProblemHttpResult>> SignInAsync(
        SignInRequest request, SignInCheck check, IAntiforgery antiforgery, HttpContext http)
    {
        if (check.FindRefusal(request) is { } refusal)
        {
            return Refuse(refusal);
        }

        if (http.User.FindSessionId() is null)
        {
            http.User = OperatorPrincipal.Create();
            await http.SignInAsync(http.User);
        }

        return Describe(antiforgery, http);
    }

    /// <summary>Gives a code for a one-time link to a caller that knows the secret.</summary>
    private static Results<Ok<SignInLinkResponse>, ProblemHttpResult> CreateLink(
        SignInLinkRequest request, OperatorSecret secret, SignInCodeStore codes) =>
        secret.Matches(request.Secret)
            ? TypedResults.Ok(new SignInLinkResponse(codes.Create()))
            : Refuse(SignInCheck.WrongSecret);

    private static ProblemHttpResult Refuse(string detail) =>
        TypedResults.Problem(detail, statusCode: StatusCodes.Status403Forbidden);

    private static Ok<SessionResponse> Describe(IAntiforgery antiforgery, HttpContext http) =>
        TypedResults.Ok(new SessionResponse(antiforgery.GetAndStoreTokens(http).RequestToken!));

    private static async Task<NoContent> SignOutAsync(HttpContext http)
    {
        await http.SignOutAsync();
        return TypedResults.NoContent();
    }
}

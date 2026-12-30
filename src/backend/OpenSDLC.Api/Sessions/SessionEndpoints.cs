using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Api.Sessions.Requests;
using OpenSDLC.Api.Sessions.Responses;

namespace OpenSDLC.Api.Sessions;

/// <summary>Signs the operator in, returns the open session and signs out.</summary>
public static class SessionEndpoints
{
    public const string Path = "/session";

    /// <summary>The header in which every write sends the CSRF token.</summary>
    public const string CsrfHeader = "X-CSRF-Token";

    internal static IEndpointRouteBuilder MapSession(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Path, SignInAsync)
            .AllowAnonymous()
            .DisableAntiforgery()
            .RequireRateLimiting(SignInLimit.Policy)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
        endpoints.MapGet(Path, Describe);
        endpoints.MapDelete(Path, (Delegate)SignOutAsync);
        return endpoints;
    }

    /// <summary>Opens a session, or returns the one that this browser already has.</summary>
    private static async Task<Results<Ok<SessionResponse>, ProblemHttpResult>> SignInAsync(
        SignInRequest request, OperatorSecret secret, IAntiforgery antiforgery, HttpContext http)
    {
        if (!secret.Matches(request.Secret))
        {
            return TypedResults.Problem(
                "This is not the secret of this installation.", statusCode: StatusCodes.Status403Forbidden);
        }

        if (http.User.FindSessionId() is null)
        {
            http.User = OperatorPrincipal.Create();
            await http.SignInAsync(http.User);
        }

        return Describe(antiforgery, http);
    }

    private static Ok<SessionResponse> Describe(IAntiforgery antiforgery, HttpContext http) =>
        TypedResults.Ok(new SessionResponse(antiforgery.GetAndStoreTokens(http).RequestToken!));

    private static async Task<NoContent> SignOutAsync(HttpContext http)
    {
        await http.SignOutAsync();
        return TypedResults.NoContent();
    }
}

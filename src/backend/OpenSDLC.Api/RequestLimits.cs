using Microsoft.AspNetCore.RateLimiting;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Sessions;

namespace OpenSDLC.Api;

/// <summary>Collects the request limits of the host and words the refusal at any of them.</summary>
internal static class RequestLimits
{
    public static IServiceCollection AddRequestLimits(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.AddSignInLimit();
            options.AddEventStreamLimit();
            options.OnRejected = RefuseAsync;
        });

    private static ValueTask RefuseAsync(OnRejectedContext rejected, CancellationToken cancellation) =>
        new(TypedResults
            .Problem("Too many requests. Wait a minute, then try again.", statusCode: StatusCodes.Status429TooManyRequests)
            .ExecuteAsync(rejected.HttpContext));
}

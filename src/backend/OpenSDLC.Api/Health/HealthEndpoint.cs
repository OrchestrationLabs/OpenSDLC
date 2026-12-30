namespace OpenSDLC.Api.Health;

/// <summary>Reports that the API process is up, also without a session. The UI calls it to show connectivity.</summary>
public static class HealthEndpoint
{
    public const string Path = "/health";

    public const string HealthyStatus = "healthy";

    internal static IEndpointRouteBuilder MapHealth(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(Path, () => TypedResults.Ok(new HealthResponse(HealthyStatus))).AllowAnonymous();
        return endpoints;
    }
}

namespace OpenSDLC.Api;

/// <summary>Keeps every unexpected error response empty, in development too. The details go to the log.</summary>
internal static class ErrorResponses
{
    public static IServiceCollection AddEmptyErrorResponses(this IServiceCollection services) =>
        services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

    /// <summary>Must run first. The developer error page would repeat the cookies and the CSRF token of the request.</summary>
    public static IApplicationBuilder UseEmptyErrorResponses(this IApplicationBuilder app) =>
        app.UseExceptionHandler(errors => errors.Run(_ => Task.CompletedTask));
}

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace OpenSDLC.Api.Sessions;

/// <summary>Adds the operator session to the host and requires it on every endpoint that does not opt out.</summary>
internal static class SessionSetup
{
    /// <summary>The setting that names another file for the secret.</summary>
    private const string SecretFileSetting = "OperatorSecretFile";

    private const string CookieName = "opensdlc.session";

    private static readonly string DefaultSecretFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".opensdlc", "operator-secret");

    public static IServiceCollection AddOperatorSession(this IServiceCollection services)
    {
        services.AddSingleton(ReadSecret);
        services.AddSingleton<SessionStore>();
        services.AddSingleton<SignInCodeStore>();
        services.AddSingleton<SignInCheck>();
        services.AddSingleton<IAntiforgeryAdditionalDataProvider, SessionTokenBinding>();
        services.AddAntiforgery(options =>
        {
            options.HeaderName = SessionEndpoints.CsrfHeader;
            options.SuppressReadingTokenFromFormBody = true;
        });
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
            .Configure<SessionStore>(ConfigureCookie);
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        return services;
    }

    /// <summary>Checks the session and then the origin and token of a write, before any endpoint runs.</summary>
    public static WebApplication UseOperatorSession(this WebApplication app)
    {
        app.Services.GetRequiredService<OperatorSecret>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<CrossSiteWriteGuard>();
        return app;
    }

    public static string SecretFileIn(IConfiguration settings) => settings[SecretFileSetting] ?? DefaultSecretFile;

    private static OperatorSecret ReadSecret(IServiceProvider services)
    {
        var path = SecretFileIn(services.GetRequiredService<IConfiguration>());
        var secret = OperatorSecret.ReadOrCreate(path);
        SessionLog.SecretReady(services.GetRequiredService<ILogger<OperatorSecret>>(), path);
        return secret;
    }

    private static void ConfigureCookie(CookieAuthenticationOptions options, SessionStore sessions)
    {
        options.SessionStore = sessions;
        options.ExpireTimeSpan = SessionStore.Lifetime;
        options.SlidingExpiration = false;
        options.Cookie.Name = CookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    }
}

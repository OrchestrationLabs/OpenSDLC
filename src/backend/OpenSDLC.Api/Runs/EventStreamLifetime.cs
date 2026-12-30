using OpenSDLC.Api.Sessions;

namespace OpenSDLC.Api.Runs;

/// <summary>Says when an event stream must close: the client left, its session ended or the application stops.</summary>
internal sealed class EventStreamLifetime(SessionStore sessions, IHostApplicationLifetime application)
{
    /// <summary>The caller disposes the source when the stream is closed.</summary>
    public CancellationTokenSource EndOf(HttpContext http) => CancellationTokenSource.CreateLinkedTokenSource(
        http.RequestAborted, sessions.EndOf(http.User), application.ApplicationStopping);
}

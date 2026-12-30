using System.Collections.Concurrent;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace OpenSDLC.Api.Sessions;

/// <summary>Keeps the open sessions in memory. A cookie only names one, so it is worthless once its session is removed.</summary>
internal sealed class SessionStore(TimeProvider clock) : ITicketStore
{
    /// <summary>How long a session lasts. Using it does not extend it.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(12);

    private readonly ConcurrentDictionary<string, StoredSession> _sessions = new(StringComparer.Ordinal);

    public Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var id = ticket.Principal.FindSessionId() ?? throw new InvalidOperationException("The ticket has no session id.");
        var session = new StoredSession(ticket, new CancellationTokenSource(Lifetime, clock));
        _sessions[id] = session;
        session.Ended.Register(() => _sessions.TryRemove(id, out _));
        return Task.FromResult(id);
    }

    public Task RenewAsync(string key, AuthenticationTicket ticket) =>
        throw new NotSupportedException("A session has a fixed lifetime.");

    public Task<AuthenticationTicket?> RetrieveAsync(string key) =>
        Task.FromResult(_sessions.GetValueOrDefault(key)?.Ticket);

    public async Task RemoveAsync(string key)
    {
        if (_sessions.TryRemove(key, out var session))
        {
            await session.Ending.CancelAsync();
            session.Ending.Dispose();
        }
    }

    /// <summary>Is cancelled when the session of this user is signed out or expires.</summary>
    public CancellationToken EndOf(ClaimsPrincipal user) =>
        user.FindSessionId() is { } id && _sessions.TryGetValue(id, out var session)
            ? session.Ended
            : new CancellationToken(canceled: true);
}

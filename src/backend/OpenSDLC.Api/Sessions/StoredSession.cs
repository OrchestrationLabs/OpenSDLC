using Microsoft.AspNetCore.Authentication;

namespace OpenSDLC.Api.Sessions;

/// <summary>An open session and the signal that it ends.</summary>
internal sealed record StoredSession(AuthenticationTicket Ticket, CancellationTokenSource Ending)
{
    public CancellationToken Ended { get; } = Ending.Token;
}

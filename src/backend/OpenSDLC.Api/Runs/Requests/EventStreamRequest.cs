using Microsoft.AspNetCore.Mvc;

namespace OpenSDLC.Api.Runs.Requests;

/// <summary>Which entries a client still needs. A browser that reconnects sends the last id it saw.</summary>
internal sealed record EventStreamRequest(
    Guid Id, int? After, [FromHeader(Name = RunEventsEndpoint.LastEventIdHeader)] int? LastEventId)
{
    public int Seen => LastEventId ?? After ?? 0;
}

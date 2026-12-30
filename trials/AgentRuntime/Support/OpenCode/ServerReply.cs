using System.Net;
using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

/// <summary>The status and the body of one answer of OpenCode's server API.</summary>
internal sealed record ServerReply(HttpStatusCode Status, string Text)
{
    public JsonElement Json => JsonSerializer.Deserialize<JsonElement>(Text);
}

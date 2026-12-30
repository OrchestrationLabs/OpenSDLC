using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

/// <summary>One request that OpenCode sent to the model.</summary>
internal sealed record ModelRequest(JsonElement Body)
{
    /// <summary>The tools on offer. OpenCode offers none when it asks for a title or a summary.</summary>
    public IReadOnlyList<string> Tools => Body.TryGetProperty("tools", out var tools)
        ? [.. tools.EnumerateArray().Select(tool => tool.GetProperty("function").GetProperty("name").GetString()!)]
        : [];

    public IReadOnlyList<string> Roles =>
        [.. Messages.Select(message => message.GetProperty("role").GetString()!)];

    /// <summary>The content of the last message.</summary>
    public string LastContent => Messages[^1].GetProperty("content").ToString();

    private IReadOnlyList<JsonElement> Messages => [.. Body.GetProperty("messages").EnumerateArray()];

    /// <summary>True when the text appears anywhere in the messages, the system prompt included.</summary>
    public bool Contains(string text) => Body.GetProperty("messages").GetRawText().Contains(text, StringComparison.Ordinal);
}

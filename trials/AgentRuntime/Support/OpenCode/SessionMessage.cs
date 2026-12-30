using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

/// <summary>A message as OpenCode stores it.</summary>
internal sealed record SessionMessage(JsonElement Json)
{
    public string Id => Info.GetProperty("id").GetString()!;

    public bool IsFromAgent => Info.GetProperty("role").GetString() == "assistant";

    /// <summary>The reason the model gave for the end. Null when no end arrived.</summary>
    public string? Finish => Info.TryGetProperty("finish", out var finish) ? finish.GetString() : null;

    /// <summary>The name of the error that ended the message.</summary>
    public string? Error => Info.TryGetProperty("error", out var error) ? error.GetProperty("name").GetString() : null;

    public bool HasEndTime => Info.GetProperty("time").TryGetProperty("completed", out _);

    public decimal Cost => Info.GetProperty("cost").GetDecimal();

    public JsonElement Tokens => Info.GetProperty("tokens");

    public string Text => string.Concat(Parts("text").Select(part => part.GetProperty("text").GetString()));

    /// <summary>The state of the only tool call in the message.</summary>
    public JsonElement ToolState => Parts("tool").Single().GetProperty("state");

    private JsonElement Info => Json.GetProperty("info");

    public IEnumerable<JsonElement> Parts(string type) =>
        Json.GetProperty("parts").EnumerateArray().Where(part => part.GetProperty("type").GetString() == type);
}

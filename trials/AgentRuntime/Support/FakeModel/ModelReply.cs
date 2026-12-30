using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

/// <summary>One scripted answer of the fake model.</summary>
internal sealed record ModelReply
{
    public static readonly ModelUsage DefaultUsage = new(Prompt: 100, Completion: 20, Cached: 40);

    /// <summary>The text, one stream chunk per item.</summary>
    public IReadOnlyList<string> Words { get; private init; } = [];

    /// <summary>The tool to call instead of saying something.</summary>
    public string? Tool { get; private init; }

    public string Arguments { get; private init; } = "{}";

    /// <summary>The wait after each chunk.</summary>
    public TimeSpan Gap { get; init; }

    /// <summary>Null leaves the counts out of the stream.</summary>
    public ModelUsage? Usage { get; init; } = DefaultUsage;

    public ReplyEnding End { get; init; }

    /// <summary>The HTTP status. Anything but 200 replaces the stream with an error.</summary>
    public int Status { get; init; } = StatusCodes.Status200OK;

    /// <summary>Completes just before the last chunk leaves.</summary>
    public TaskCompletionSource? Ending { get; init; }

    /// <summary>The wait the provider asks for before the next attempt. Null leaves it to OpenCode.</summary>
    public TimeSpan? RetryAfter { get; init; }

    public static ModelReply Says(params string[] words) => new() { Words = words };

    public static ModelReply Refuses(int status) => new() { Status = status };

    public static ModelReply Calls(string tool, object arguments) =>
        new() { Tool = tool, Arguments = JsonSerializer.Serialize(arguments) };

    /// <summary>Calls the shell tool, which runs in the throwaway repository.</summary>
    public static ModelReply Runs(string command) => Calls("bash", new { command, description = "Synthetic command" });

    /// <summary>Asks the operator one question with two options.</summary>
    public static ModelReply Asks(string question, params string[] options) => Calls("question", new
    {
        questions = new[]
        {
            new { question, header = "Choice", options = options.Select(label => new { label, description = label }) },
        },
    });
}

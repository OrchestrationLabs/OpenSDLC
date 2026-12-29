using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Modules.Execution.Contracts.Messages;

/// <summary>The outcome of sending a message. Exactly one of the stored entry and the refusal is set.</summary>
public sealed class SendMessageResult
{
    private SendMessageResult(ThreadEntry? entry, SendMessageRefusal? refusal)
    {
        Entry = entry;
        Refusal = refusal;
    }

    public ThreadEntry? Entry { get; }

    public SendMessageRefusal? Refusal { get; }

    public static SendMessageResult Stored(ThreadEntry entry) => new(entry, null);

    public static SendMessageResult Refused(SendMessageRefusal refusal) => new(null, refusal);
}

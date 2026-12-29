using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;

namespace OpenSDLC.Integrations.OfflineAgent;

/// <summary>Numbers and keeps the events of one attempt. Any number of readers can follow it from the start.</summary>
internal sealed class AttemptEvents
{
    private readonly Lock _gate = new();
    private ImmutableList<AgentEvent> _events = [];
    private TaskCompletionSource _appended = NewSignal();

    public bool HasEnded
    {
        get
        {
            lock (_gate)
            {
                return Ended(_events);
            }
        }
    }

    /// <summary>Adds the event built for the next sequence number.</summary>
    public void Append(Func<int, AgentEvent> create)
    {
        lock (_gate)
        {
            _events = _events.Add(create(_events.Count + 1));
            _appended.SetResult();
            _appended = NewSignal();
        }
    }

    /// <summary>Returns every event so far, then each new one until the last.</summary>
    public async IAsyncEnumerable<AgentEvent> ReadAsync([EnumeratorCancellation] CancellationToken cancellation)
    {
        for (var read = 0; ;)
        {
            var (events, appended) = Snapshot();

            for (; read < events.Count; read++)
            {
                cancellation.ThrowIfCancellationRequested();
                yield return events[read];
            }

            if (Ended(events))
            {
                yield break;
            }

            await appended.WaitAsync(cancellation);
        }
    }

    private (ImmutableList<AgentEvent> Events, Task Appended) Snapshot()
    {
        lock (_gate)
        {
            return (_events, _appended.Task);
        }
    }

    private static bool Ended(ImmutableList<AgentEvent> events) => events is [.., { EndsWork: true }];

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}

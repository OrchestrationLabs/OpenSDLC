namespace OpenSDLC.IntegrationTests.Support.Fakes;

/// <summary>A timer of <see cref="ManualClock"/>. It fires at most once for each due time.</summary>
internal sealed class ManualTimer(TimeProvider clock, Action fire) : ITimer
{
    private DateTimeOffset? _due;

    public bool Change(TimeSpan dueTime, TimeSpan period)
    {
        _due = dueTime == Timeout.InfiniteTimeSpan ? null : clock.GetUtcNow() + dueTime;
        return true;
    }

    public void FireIfDue(DateTimeOffset now)
    {
        if (_due <= now)
        {
            _due = null;
            fire();
        }
    }

    public void Dispose() => _due = null;

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}

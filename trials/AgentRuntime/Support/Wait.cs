using System.Diagnostics;

namespace OpenSDLC.Trials.AgentRuntime.Support;

/// <summary>Waits for something that OpenCode does in its own time.</summary>
internal static class Wait
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan Pause = TimeSpan.FromMilliseconds(25);

    /// <summary>Asks until the condition holds. Fails the test when it never does.</summary>
    public static async Task UntilAsync(string what, Func<Task<bool>> holds)
    {
        var watch = Stopwatch.StartNew();

        while (!await holds())
        {
            Assert.True(watch.Elapsed < Patience, $"Waited {Patience.TotalSeconds} seconds in vain until {what}.");
            await Task.Delay(Pause, TestContext.Current.CancellationToken);
        }
    }

    /// <inheritdoc cref="UntilAsync(string, Func{Task{bool}})" />
    public static Task UntilAsync(string what, Func<bool> holds) => UntilAsync(what, () => Task.FromResult(holds()));

    /// <summary>Lets time pass in which something could still go wrong.</summary>
    public static Task ForAsync(TimeSpan time) => Task.Delay(time, TestContext.Current.CancellationToken);
}

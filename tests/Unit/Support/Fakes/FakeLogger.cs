using System.Threading.Channels;
using Microsoft.Extensions.Logging;

namespace OpenSDLC.UnitTests.Support.Fakes;

/// <summary>Shows each scope and message in order, with the exception that a real logger would print.</summary>
internal sealed class FakeLogger<T> : ILogger<T>
{
    private readonly Channel<string> _lines = Channel.CreateUnbounded<string>();

    public IAsyncEnumerable<string> ReadAsync(int count, CancellationToken cancellation) =>
        _lines.Reader.ReadAllAsync(cancellation).Take(count);

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        _lines.Writer.TryWrite($"Scope: {state}");
        return null;
    }

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter) =>
        _lines.Writer.TryWrite($"{logLevel}: {formatter(state, exception)}{exception}");
}

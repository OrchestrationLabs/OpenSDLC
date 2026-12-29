using System.Collections.Concurrent;
using OpenTelemetry;
using OpenTelemetry.Logs;

namespace OpenSDLC.IntegrationTests.Support.Telemetry;

/// <summary>Records everything the telemetry pipeline would export of each log line: message, values, scopes and exception.</summary>
internal sealed class LogRecorder : BaseProcessor<LogRecord>
{
    private readonly ConcurrentQueue<string> _lines = new();

    public IReadOnlyCollection<string> Lines => _lines;

    public override void OnEnd(LogRecord data)
    {
        var values = new List<string> { $"{data.FormattedMessage} {data.Exception}" };
        values.AddRange(Describe(data.Attributes ?? []));
        data.ForEachScope((scope, found) => found.AddRange(Describe(scope)), values);
        _lines.Enqueue(string.Join(' ', values));
    }

    private static IEnumerable<string> Describe(LogRecordScope scope)
    {
        foreach (var pair in scope)
        {
            yield return $"{pair.Key}={pair.Value}";
        }
    }

    private static IEnumerable<string> Describe(IEnumerable<KeyValuePair<string, object?>> pairs) =>
        pairs.Select(pair => $"{pair.Key}={pair.Value}");
}

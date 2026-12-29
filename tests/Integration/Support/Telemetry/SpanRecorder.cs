using System.Collections.Concurrent;
using System.Diagnostics;
using OpenTelemetry;

namespace OpenSDLC.IntegrationTests.Support.Telemetry;

/// <summary>Records the trace source and the content of every span that reaches the telemetry pipeline.</summary>
internal sealed class SpanRecorder : BaseProcessor<Activity>
{
    private readonly ConcurrentDictionary<string, byte> _sources = new(StringComparer.Ordinal);
    private readonly ConcurrentQueue<string> _lines = new();

    public ICollection<string> Sources => _sources.Keys;

    public IReadOnlyCollection<string> Lines => _lines;

    public override void OnEnd(Activity data)
    {
        _sources.TryAdd(data.Source.Name, 0);
        var tags = data.TagObjects.Concat(data.Events.SelectMany(one => one.Tags));
        _lines.Enqueue($"{data.DisplayName} {string.Join(' ', tags.Select(tag => $"{tag.Key}={tag.Value}"))}");
    }
}

using System.Collections.Concurrent;
using System.Diagnostics;
using OpenTelemetry;

namespace OpenSDLC.IntegrationTests.Support.Telemetry;

/// <summary>Records the trace source of every span that reaches the telemetry pipeline.</summary>
internal sealed class SpanRecorder : BaseProcessor<Activity>
{
    private readonly ConcurrentDictionary<string, byte> _sources = new(StringComparer.Ordinal);

    public ICollection<string> Sources => _sources.Keys;

    public override void OnEnd(Activity data) => _sources.TryAdd(data.Source.Name, 0);
}

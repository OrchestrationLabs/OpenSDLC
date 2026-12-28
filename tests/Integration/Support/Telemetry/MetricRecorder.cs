using System.Collections.Concurrent;
using OpenTelemetry;
using OpenTelemetry.Metrics;

namespace OpenSDLC.IntegrationTests.Support.Telemetry;

/// <summary>Records every metric that the telemetry pipeline exports, as "meter/metric".</summary>
internal sealed class MetricRecorder : BaseExporter<Metric>
{
    private readonly ConcurrentDictionary<string, byte> _metrics = new(StringComparer.Ordinal);

    public ICollection<string> Metrics => _metrics.Keys;

    public override ExportResult Export(in Batch<Metric> batch)
    {
        foreach (var metric in batch)
        {
            _metrics.TryAdd($"{metric.MeterName}/{metric.Name}", 0);
        }

        return ExportResult.Success;
    }
}

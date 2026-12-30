using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Api.Projects;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Telemetry;
using OpenSDLC.ServiceDefaults;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace OpenSDLC.IntegrationTests.ServiceDefaults;

/// <summary>Runs against PostgreSQL. Each test reads a project, which is one SQL command.</summary>
public sealed class SqlTelemetryTests(ApiFixture api)
{
    [Fact]
    public async Task ASqlCommandIsTraced()
    {
        using var spans = new SpanRecorder();
        await using var host = api.StartApi(
            services => services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddProcessor(spans)));

        await ReadAProjectAsync(host);
        host.Services.GetRequiredService<TracerProvider>().ForceFlush();

        Assert.Contains(ServiceTelemetry.SqlSourceName, spans.Sources);
    }

    [Fact]
    public async Task ASqlCommandIsMeasured()
    {
        using var metrics = new MetricRecorder();
        using var reader = new BaseExportingMetricReader(metrics);
        await using var host = api.StartApi(
            services => services.ConfigureOpenTelemetryMeterProvider(metering => metering.AddReader(reader)));

        await ReadAProjectAsync(host);
        host.Services.GetRequiredService<MeterProvider>().ForceFlush();

        Assert.Contains(
            metrics.Metrics, metric => metric.StartsWith($"{ServiceTelemetry.SqlSourceName}/", StringComparison.Ordinal));
    }

    private static async Task ReadAProjectAsync(WebApplicationFactory<Program> host)
    {
        using var client = await host.CreateSignedInClientAsync();
        using var response = await client.GetAsync(
            new Uri($"{ProjectEndpoints.Path}/{Guid.Empty}", UriKind.Relative), TestContext.Current.CancellationToken);
    }
}

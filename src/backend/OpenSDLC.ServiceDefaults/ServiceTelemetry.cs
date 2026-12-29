using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace OpenSDLC.ServiceDefaults;

/// <summary>Telemetry that every OpenSDLC service sends the same way.</summary>
public static class ServiceTelemetry
{
    /// <summary>The setting that names the collector. Aspire sets it. Without it nothing is exported.</summary>
    public const string OtlpEndpointSetting = "OTEL_EXPORTER_OTLP_ENDPOINT";

    /// <summary>The name Npgsql gives its meter and its trace source.</summary>
    public const string SqlSourceName = "Npgsql";

    /// <summary>Adds logs, metrics and traces, and exports them when a collector is configured.</summary>
    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });
        var telemetry = builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddRuntimeInstrumentation()
                .AddMeter(SqlSourceName))
            .WithTracing(tracing => tracing
                .AddSource(builder.Environment.ApplicationName, SqlSourceName)
                .AddAspNetCoreInstrumentation());

        if (!string.IsNullOrWhiteSpace(builder.Configuration[OtlpEndpointSetting]))
        {
            telemetry.UseOtlpExporter();
        }

        return builder;
    }
}

using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace OpenSDLC.Api.Runs;

/// <summary>Limits how many event streams are open at once, for one run and for all runs together.</summary>
internal static class EventStreamLimit
{
    public const string Policy = "event-streams";

    private const int PerRun = 10;

    private const int InTotal = 50;

    public static void AddEventStreamLimit(this RateLimiterOptions options)
    {
        options.AddPolicy(Policy, http => Limit(RunOf(http), PerRun));
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
            http => IsEventStream(http) ? Limit(Policy, InTotal) : RateLimitPartition.GetNoLimiter(string.Empty));
    }

    private static RateLimitPartition<TKey> Limit<TKey>(TKey key, int streams) =>
        RateLimitPartition.GetConcurrencyLimiter(key, _ => new ConcurrencyLimiterOptions { PermitLimit = streams });

    /// <summary>Parses the id, because one id can be written in several ways.</summary>
    private static Guid RunOf(HttpContext http) =>
        Guid.TryParse(http.GetRouteValue(RunEventsEndpoint.RunIdParameter) as string, out var id) ? id : Guid.Empty;

    private static bool IsEventStream(HttpContext http) =>
        http.GetEndpoint()?.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName == Policy;
}

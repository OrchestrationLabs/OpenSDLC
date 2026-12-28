using System.Text.Json;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;

namespace OpenSDLC.IntegrationTests.Support.Snapshots;

/// <summary>Writes every HTTP contract of the host as text: method, route, body, and each status with its shape.</summary>
internal static class HttpContractDescriber
{
    public static string Describe(EndpointDataSource source, JsonSerializerOptions json) =>
        string.Concat(source.Endpoints.OfType<RouteEndpoint>()
            .OrderBy(endpoint => endpoint.RoutePattern.RawText, StringComparer.Ordinal)
            .ThenBy(Methods, StringComparer.Ordinal)
            .SelectMany(endpoint => Lines(endpoint, new JsonShapeDescriber(json)))
            .Select(line => line + "\n"));

    private static IEnumerable<string> Lines(RouteEndpoint endpoint, JsonShapeDescriber shapes) =>
    [
        $"{Methods(endpoint)} {endpoint.RoutePattern.RawText}",
        .. endpoint.Metadata.GetOrderedMetadata<IAcceptsMetadata>()
            .Select(body => Line("body", body.ContentTypes, shapes.Describe(body.RequestType))),
        .. endpoint.Metadata.GetOrderedMetadata<IProducesResponseTypeMetadata>()
            .OrderBy(response => response.StatusCode)
            .Select(response => Line($"{response.StatusCode}", response.ContentTypes, shapes.Describe(response.Type))),
    ];

    private static string Methods(RouteEndpoint endpoint) =>
        string.Join(',', endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? []);

    private static string Line(string label, IEnumerable<string> contentTypes, string shape) =>
        "  " + string.Join(' ', new[] { label, string.Join(',', contentTypes), shape }.Where(part => part.Length > 0));
}

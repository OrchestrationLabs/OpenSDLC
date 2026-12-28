using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;

namespace OpenSDLC.IntegrationTests.Support.Snapshots;

/// <summary>Writes every HTTP contract of the host as text: method, route, body, and each status with its shape.</summary>
internal static class HttpContractDescriber
{
    private const string OwnNamespace = "OpenSDLC";

    private static readonly Dictionary<Type, string> JsonNames = new()
    {
        [typeof(string)] = "string",
        [typeof(Guid)] = "guid",
        [typeof(int)] = "int",
        [typeof(bool)] = "bool",
    };

    public static string Describe(EndpointDataSource source, JsonSerializerOptions json) =>
        string.Concat(source.Endpoints.OfType<RouteEndpoint>()
            .OrderBy(endpoint => endpoint.RoutePattern.RawText, StringComparer.Ordinal)
            .ThenBy(Methods, StringComparer.Ordinal)
            .SelectMany(endpoint => Lines(endpoint, json))
            .Select(line => line + "\n"));

    /// <summary>Describes a type as the serializer writes it. A type inside itself is named, not repeated.</summary>
    public static string Shape(Type type, JsonSerializerOptions json, params Type[] outer)
    {
        if (Nullable.GetUnderlyingType(type) is { } value)
        {
            return Shape(value, json, outer);
        }

        var info = json.GetTypeInfo(type);

        return info.Kind switch
        {
            JsonTypeInfoKind.Enumerable => $"{Shape(info.ElementType!, json, outer)}[]",
            JsonTypeInfoKind.Dictionary => $"map<{Shape(info.ElementType!, json, outer)}>",
            JsonTypeInfoKind.Object when IsOwn(type) && !outer.Contains(type) =>
                $"{type.Name} {{ {string.Join(", ", info.Properties.Select(field => Field(field, json, [.. outer, type])))} }}",
            _ => JsonNames.GetValueOrDefault(type, type.Name),
        };
    }

    private static IEnumerable<string> Lines(RouteEndpoint endpoint, JsonSerializerOptions json) =>
    [
        $"{Methods(endpoint)} {endpoint.RoutePattern.RawText}",
        .. endpoint.Metadata.GetOrderedMetadata<IAcceptsMetadata>()
            .Select(body => Line("body", body.ContentTypes, ShapeOrNothing(body.RequestType, json))),
        .. endpoint.Metadata.GetOrderedMetadata<IProducesResponseTypeMetadata>()
            .OrderBy(response => response.StatusCode)
            .Select(response => Line($"{response.StatusCode}", response.ContentTypes, ShapeOrNothing(response.Type, json))),
    ];

    private static string Methods(RouteEndpoint endpoint) =>
        string.Join(',', endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? []);

    private static string Line(string label, IEnumerable<string> contentTypes, string shape) =>
        "  " + string.Join(' ', new[] { label, string.Join(',', contentTypes), shape }.Where(part => part.Length > 0));

    private static string ShapeOrNothing(Type? type, JsonSerializerOptions json) =>
        type is null || type == typeof(void) ? string.Empty : Shape(type, json);

    private static string Field(JsonPropertyInfo field, JsonSerializerOptions json, Type[] outer)
    {
        var optional = field.IsGetNullable || Nullable.GetUnderlyingType(field.PropertyType) is not null;

        return $"{field.Name}: {Shape(field.PropertyType, json, outer)}{(optional ? "?" : string.Empty)}";
    }

    private static bool IsOwn(Type type) =>
        type.Namespace?.StartsWith(OwnNamespace, StringComparison.Ordinal) == true;
}

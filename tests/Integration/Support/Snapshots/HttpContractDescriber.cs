using System.Reflection;
using System.Text.Json;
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

    public static string Describe(EndpointDataSource source) =>
        string.Concat(source.Endpoints.OfType<RouteEndpoint>()
            .OrderBy(endpoint => endpoint.RoutePattern.RawText, StringComparer.Ordinal)
            .ThenBy(Methods, StringComparer.Ordinal)
            .SelectMany(Lines)
            .Select(line => line + "\n"));

    private static IEnumerable<string> Lines(RouteEndpoint endpoint) =>
    [
        $"{Methods(endpoint)} {endpoint.RoutePattern.RawText}",
        .. endpoint.Metadata.GetOrderedMetadata<IAcceptsMetadata>()
            .Select(body => Line("body", body.ContentTypes, body.RequestType)),
        .. endpoint.Metadata.GetOrderedMetadata<IProducesResponseTypeMetadata>()
            .OrderBy(response => response.StatusCode)
            .Select(response => Line($"{response.StatusCode}", response.ContentTypes, response.Type)),
    ];

    private static string Methods(RouteEndpoint endpoint) =>
        string.Join(',', endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? []);

    private static string Line(string label, IEnumerable<string> contentTypes, Type? type) =>
        "  " + string.Join(' ', new[] { label, string.Join(',', contentTypes), Shape(type) }.Where(part => part.Length > 0));

    private static string Shape(Type? type)
    {
        if (type is null || type == typeof(void))
        {
            return string.Empty;
        }

        return type.Namespace?.StartsWith(OwnNamespace, StringComparison.Ordinal) == true
            ? $"{type.Name} {{ {string.Join(", ", type.GetProperties().Select(Field))} }}"
            : type.Name;
    }

    private static string Field(PropertyInfo property)
    {
        var name = JsonNamingPolicy.CamelCase.ConvertName(property.Name);
        var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        var optional = type != property.PropertyType
            || new NullabilityInfoContext().Create(property).ReadState == NullabilityState.Nullable;

        return $"{name}: {JsonNames.GetValueOrDefault(type, type.Name)}{(optional ? "?" : string.Empty)}";
    }
}

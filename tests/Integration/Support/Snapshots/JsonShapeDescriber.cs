using System.Net.ServerSentEvents;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace OpenSDLC.IntegrationTests.Support.Snapshots;

/// <summary>
/// Writes a type as the serializer sees it. <c>?</c> after a type means null is possible,
/// and <c>?</c> after a name means the field can be left out.
/// </summary>
internal sealed class JsonShapeDescriber(JsonSerializerOptions json)
{
    private const string OwnNamespace = "OpenSDLC";

    private static readonly Dictionary<Type, string> JsonNames = new()
    {
        [typeof(string)] = "string",
        [typeof(Guid)] = "guid",
        [typeof(int)] = "int",
        [typeof(bool)] = "bool",
        [typeof(DateTimeOffset)] = "time",
    };

    private readonly NullabilityInfoContext _nullability = new();

    /// <summary>Describes a body, or returns nothing when there is none.</summary>
    public string Describe(Type? type) =>
        type is null || type == typeof(void) ? string.Empty : Shape(type, null, []);

    /// <summary>A type inside itself is named, not repeated.</summary>
    private string Shape(Type type, NullabilityInfo? nullability, Type[] outer)
    {
        if (Nullable.GetUnderlyingType(type) is { } value)
        {
            return Shape(value, null, outer);
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(SseItem<>))
        {
            return $"event {Shape(type.GetGenericArguments()[0], null, outer)}";
        }

        if (type.IsEnum)
        {
            return string.Join('|', Enum.GetValues(type).Cast<object>().Select(one => JsonSerializer.Serialize(one, type, json)));
        }

        var info = json.GetTypeInfo(type);

        return info.Kind switch
        {
            JsonTypeInfoKind.Enumerable => $"{Element(info.ElementType!, nullability, outer)}[]",
            JsonTypeInfoKind.Dictionary => $"map<{Element(info.ElementType!, nullability, outer)}>",
            JsonTypeInfoKind.Object when IsOwn(type) && !outer.Contains(type) =>
                $"{type.Name} {{ {string.Join(", ", Fields(info, [.. outer, type]))} }}",
            _ => JsonNames.GetValueOrDefault(type, type.Name),
        };
    }

    private string Element(Type element, NullabilityInfo? collection, Type[] outer)
    {
        var nullability = collection?.ElementType ?? collection?.GenericTypeArguments.LastOrDefault();
        var isNullable = IsNullable(element) || nullability?.ReadState == NullabilityState.Nullable;

        return Shape(element, nullability, outer) + Mark(isNullable);
    }

    private IEnumerable<string> Fields(JsonTypeInfo info, Type[] outer) =>
        info.Properties
            .Where(field => field.Get is not null || field.Set is not null)
            .Select(field => Field(field, outer));

    private string Field(JsonPropertyInfo field, Type[] outer)
    {
        var nullability = field.AttributeProvider is PropertyInfo property ? _nullability.Create(property) : null;
        var required = field.IsRequired ? "required " : string.Empty;
        var name = $"{required}{field.Name}{Mark(field.ShouldSerialize is not null)}";
        var isNullable = field.IsGetNullable || IsNullable(field.PropertyType);

        return $"{name}: {Shape(field.PropertyType, nullability, outer)}{Mark(isNullable)}";
    }

    private static string Mark(bool isMarked) => isMarked ? "?" : string.Empty;

    private static bool IsNullable(Type type) => Nullable.GetUnderlyingType(type) is not null;

    private static bool IsOwn(Type type) =>
        type.Namespace?.StartsWith(OwnNamespace, StringComparison.Ordinal) == true;
}

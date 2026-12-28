using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>
/// Finds tables that a module maps outside its own schema. A module's schema is the last
/// part of its root namespace in lower case. It reads every table of the relational model,
/// so split and join tables count. Raw SQL is not seen.
/// </summary>
internal static class SchemaRules
{
    private const string UnusedConnection = "Host=schema-rule";

    private const string NoSchema = "(default)";

    /// <summary>The database contexts that the modules declare.</summary>
    public static IReadOnlyList<Type> Contexts(IEnumerable<Assembly> assemblies, IReadOnlyCollection<string> roots) =>
    [
        .. assemblies.SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsSubclassOf(typeof(DbContext)) && !type.IsAbstract && RootOf(type, roots) is not null)
            .OrderBy(type => type.FullName, StringComparer.Ordinal),
    ];

    public static IReadOnlyList<string> TablesOutsideModuleSchema(
        IEnumerable<Assembly> assemblies, IReadOnlyCollection<string> roots) =>
        [.. Contexts(assemblies, roots).SelectMany(context => Outside(context, SchemaOf(RootOf(context, roots)!)))];

    private static IEnumerable<string> Outside(Type contextType, string schema)
    {
        using var context = Create(contextType);

        return
        [
            .. context.Model.GetRelationalModel().Tables
                .Where(table => !string.Equals(table.Schema, schema, StringComparison.Ordinal))
                .Select(table => $"{contextType.FullName}: {table.Schema ?? NoSchema}.{table.Name} is outside schema {schema}")
                .Order(StringComparer.Ordinal),
        ];
    }

    private static DbContext Create(Type contextType)
    {
        var options = (DbContextOptionsBuilder)Activator.CreateInstance(
            typeof(DbContextOptionsBuilder<>).MakeGenericType(contextType))!;
        options.UseNpgsql(UnusedConnection);

        return (DbContext)Activator.CreateInstance(contextType, options.Options)!;
    }

    private static string? RootOf(Type type, IReadOnlyCollection<string> roots) =>
        roots.FirstOrDefault(root => Namespaces.IsWithin(type.Namespace ?? string.Empty, root));

    private static string SchemaOf(string root) =>
        root[(root.LastIndexOf('.') + 1)..].ToLowerInvariant();
}

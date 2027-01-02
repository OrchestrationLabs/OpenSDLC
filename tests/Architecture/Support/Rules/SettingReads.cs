using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>Finds code that handles all settings or reads the environment instead of taking typed options.</summary>
internal static class SettingReads
{
    private const string AllSettings = "Microsoft.Extensions.Configuration.IConfiguration";

    private const string EnvironmentType = "System.Environment";

    /// <summary>The files that turn settings into options or registrations.</summary>
    private static readonly HashSet<string> StartupFiles = new(StringComparer.Ordinal)
    {
        Path.Combine("src", "backend", "OpenSDLC.Api", "Program.cs"),
        Path.Combine("src", "backend", "OpenSDLC.ServiceDefaults", "ServiceTelemetry.cs"),
    };

    /// <summary>Returns each read as "path: name", once per file. The files are the source text by path.</summary>
    public static IReadOnlyList<string> In(IReadOnlyDictionary<string, string> files) =>
    [
        .. CompiledSources.Of(files)
            .Where(model => !StartupFiles.Contains(model.SyntaxTree.FilePath))
            .SelectMany(model => NamesIn(model).Select(name => $"{model.SyntaxTree.FilePath}: {name}"))
            .Distinct(StringComparer.Ordinal),
    ];

    private static IEnumerable<string> NamesIn(SemanticModel model) =>
        model.SyntaxTree.GetRoot().DescendantNodes()
            .OfType<SimpleNameSyntax>()
            .Select(name => model.GetSymbolInfo(name).Symbol)
            .OfType<ISymbol>()
            .Where(symbol => HoldsAllSettings(TypeOf(symbol)) || ReadsTheEnvironment(symbol))
            .Select(symbol => symbol.Name);

    private static ITypeSymbol? TypeOf(ISymbol symbol) => symbol switch
    {
        ITypeSymbol type => type,
        IPropertySymbol property => property.Type,
        IFieldSymbol field => field.Type,
        IParameterSymbol parameter => parameter.Type,
        ILocalSymbol local => local.Type,
        IMethodSymbol method => method.ReturnType,
        _ => null,
    };

    private static bool HoldsAllSettings(ITypeSymbol? type) =>
        type is not null && type.AllInterfaces.Prepend(type).Any(one => one.ToDisplayString() == AllSettings);

    private static bool ReadsTheEnvironment(ISymbol symbol) =>
        symbol is IMethodSymbol { Name: nameof(Environment.GetEnvironmentVariable) or nameof(Environment.GetEnvironmentVariables) }
        && symbol.ContainingType.ToDisplayString() == EnvironmentType;
}

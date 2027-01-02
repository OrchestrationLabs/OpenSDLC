using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>
/// Finds code that reads the system clock instead of an injected <see cref="TimeProvider"/>.
/// It resolves each name with the compiler, so an alias or a static using does not hide a read.
/// </summary>
internal static class ClockReads
{
    private const string SystemProvider = "System.TimeProvider.System";

    /// <summary>The only file that may name the system provider.</summary>
    private static readonly string CompositionRoot = Path.Combine("src", "backend", "OpenSDLC.Api", "Program.cs");

    private static readonly HashSet<string> AlwaysSystemClock = new(StringComparer.Ordinal)
    {
        SystemProvider,
        "System.DateTime.Now",
        "System.DateTime.Today",
        "System.DateTime.UtcNow",
        "System.DateTimeOffset.Now",
        "System.DateTimeOffset.UtcNow",
        "System.Diagnostics.Stopwatch..ctor",
        "System.Diagnostics.Stopwatch.GetElapsedTime",
        "System.Diagnostics.Stopwatch.GetTimestamp",
        "System.Diagnostics.Stopwatch.StartNew",
        "System.Environment.TickCount",
        "System.Environment.TickCount64",
        "System.Threading.CancellationTokenSource.CancelAfter",
        "System.Threading.Thread.Sleep",
        "System.Threading.Timer..ctor",
        "System.Timers.Timer..ctor",
    };

    /// <summary>These use the system clock when they take a duration without a provider.</summary>
    private static readonly HashSet<string> SystemClockByDefault = new(StringComparer.Ordinal)
    {
        "System.Threading.CancellationTokenSource..ctor",
        "System.Threading.PeriodicTimer..ctor",
        "System.Threading.Tasks.Task.Delay",
        "System.Threading.Tasks.Task.WaitAsync",
    };

    /// <summary>Returns each read as "path: member". The files are the source text by path.</summary>
    public static IReadOnlyList<string> In(IReadOnlyDictionary<string, string> files) =>
        [.. CompiledSources.Of(files).SelectMany(model => In(model.SyntaxTree, model))];

    private static IEnumerable<string> In(SyntaxTree tree, SemanticModel model) =>
        tree.GetRoot().DescendantNodes()
            .Where(node => node is SimpleNameSyntax or BaseObjectCreationExpressionSyntax)
            .Select(node => model.GetSymbolInfo(node).Symbol)
            .OfType<ISymbol>()
            .Where(ReadsSystemClock)
            .Select(NameOf)
            .Where(name => name != SystemProvider || tree.FilePath != CompositionRoot)
            .Select(name => $"{tree.FilePath}: {name}");

    private static bool ReadsSystemClock(ISymbol symbol) =>
        AlwaysSystemClock.Contains(NameOf(symbol))
        || (symbol is IMethodSymbol method
            && SystemClockByDefault.Contains(NameOf(method))
            && Takes(method, nameof(TimeSpan), nameof(Int32))
            && !Takes(method, nameof(TimeProvider)));

    private static bool Takes(IMethodSymbol method, params string[] types) =>
        method.Parameters.Any(parameter => types.Contains(parameter.Type.Name, StringComparer.Ordinal));

    private static string NameOf(ISymbol symbol) =>
        $"{symbol.ContainingNamespace}.{symbol.ContainingType?.Name}.{symbol.Name}";
}

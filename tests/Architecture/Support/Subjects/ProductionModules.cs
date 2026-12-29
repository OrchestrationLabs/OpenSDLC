using System.Reflection;
using OpenSDLC.ArchitectureTests.Support.Rules;

namespace OpenSDLC.ArchitectureTests.Support.Subjects;

/// <summary>
/// The module assemblies that the host ships. The test project references the host,
/// so every module the host references is in the test output folder.
/// </summary>
internal static class ProductionModules
{
    public const string AssemblyPrefix = "OpenSDLC.Modules.";

    /// <summary>The namespace of every project under the integrations folder.</summary>
    public const string IntegrationsRoot = "OpenSDLC.Integrations";

    /// <summary>The project with the types that several modules share.</summary>
    public const string SharedRoot = "OpenSDLC.SharedKernel";

    public static IReadOnlyList<Assembly> Assemblies { get; } = Load(AssemblyPrefix);

    /// <summary>The integration assemblies that the host ships.</summary>
    public static IReadOnlyList<Assembly> Integrations { get; } = Load($"{IntegrationsRoot}.");

    public static Assembly SharedKernel { get; } =
        Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, $"{SharedRoot}.dll"));

    /// <summary>A module's root namespace is its assembly name.</summary>
    public static IReadOnlyList<string> Roots { get; } =
        [.. Assemblies.Select(assembly => assembly.GetName().Name!)];

    public static ModuleRules Rules() =>
        ModuleRules.Load([.. Assemblies, .. Integrations, SharedKernel], Roots, IntegrationsRoot, SharedRoot);

    /// <summary>
    /// The module projects that the host does not ship. The rules never see them,
    /// so a module project must be referenced by the host.
    /// </summary>
    public static IReadOnlyList<string> NotShipped(IEnumerable<string> projectNames) =>
        [.. projectNames.Except(Roots, StringComparer.Ordinal)];

    private static IReadOnlyList<Assembly> Load(string prefix) =>
    [
        .. Directory.EnumerateFiles(AppContext.BaseDirectory, $"{prefix}*.dll")
            .Order(StringComparer.Ordinal)
            .Select(Assembly.LoadFrom),
    ];
}

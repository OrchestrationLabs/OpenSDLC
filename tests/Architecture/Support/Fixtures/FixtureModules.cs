using OpenSDLC.ArchitectureTests.StrayModule.Domain;
using OpenSDLC.ArchitectureTests.Support.Rules;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures;

/// <summary>
/// The stand-in modules that hold the deliberate violations. Owner, Trespasser, Integrations
/// and SharedKernel are namespaces of the test assembly. StrayModule is an assembly of its own, because its
/// rule is about assemblies. None of them reaches the production build.
/// </summary>
internal static class FixtureModules
{
    private static readonly string Root = typeof(FixtureModules).Namespace!;

    private static readonly string IntegrationsRoot = $"{Root}.Integrations";

    private static readonly string SharedRoot = $"{Root}.SharedKernel";

    public static IReadOnlyList<string> Roots { get; } = [$"{Root}.Owner", $"{Root}.Trespasser"];

    public static ModuleRules Rules() =>
        ModuleRules.Load([typeof(FixtureModules).Assembly], Roots, IntegrationsRoot, SharedRoot);

    /// <summary>Reads the StrayModule assembly as a module or as an integration.</summary>
    public static ModuleRules StrayRules(bool isIntegration)
    {
        var assembly = typeof(InPlace).Assembly;
        var name = assembly.GetName().Name!;

        return isIntegration
            ? ModuleRules.Load([assembly], [], name, SharedRoot)
            : ModuleRules.Load([assembly], [name], IntegrationsRoot, SharedRoot);
    }
}

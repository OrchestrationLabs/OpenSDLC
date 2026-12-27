namespace OpenSDLC.ArchitectureTests.Support.Fixtures;

/// <summary>
/// Two stand-in modules that hold the deliberate violations. They live in the test
/// assembly, so they never reach the production build.
/// </summary>
internal static class FixtureModules
{
    private static readonly string Root = typeof(FixtureModules).Namespace!;

    public static IReadOnlyList<string> Roots { get; } = [$"{Root}.Owner", $"{Root}.Trespasser"];

    public static ModuleDependencies Dependencies() =>
        ModuleDependencies.Load([typeof(FixtureModules).Assembly], Roots);
}

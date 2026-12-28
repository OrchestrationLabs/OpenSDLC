using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class ModuleDiscoveryTests
{
    private const string UnreferencedModule = "OpenSDLC.Modules.Unreferenced";

    [Fact]
    public void TheRulesSeeEveryModuleProject()
    {
        var projects = SourceFiles.ModuleProjectNames();

        Assert.NotEmpty(projects);
        Violations.AssertNone(
            [.. ProductionModules.NotShipped(projects).Select(name => $"{name}: the host does not reference it")]);
    }

    [Fact]
    public void AModuleProjectTheHostDoesNotReferenceIsReported() =>
        Assert.Equal(
            [UnreferencedModule],
            ProductionModules.NotShipped([.. ProductionModules.Roots, UnreferencedModule]));
}

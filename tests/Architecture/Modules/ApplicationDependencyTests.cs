using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class ApplicationDependencyTests
{
    [Fact]
    public void ApplicationTypesDoNotUseTheInfrastructureOfTheirModule() =>
        Violations.AssertNone(ProductionModules.Rules().InfrastructureReferencesInApplication());

    [Fact]
    public void AnApplicationTypeThatUsesTheInfrastructureIsReported() =>
        Assert.Equal(
            [$"{typeof(ReachesStore).FullName} -> {typeof(TrespasserStore).FullName}"],
            FixtureModules.Rules().InfrastructureReferencesInApplication());
}

using Microsoft.Extensions.Logging;
using OpenSDLC.ArchitectureTests.Support;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class DomainDependencyTests
{
    [Fact]
    public void DomainTypesUseNoFrameworkTypes() =>
        Violations.AssertNone(ProductionModules.Dependencies().FrameworkReferencesInDomain());

    [Fact]
    public void AFrameworkTypeInADomainIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesFramework).FullName} -> {typeof(ILogger).FullName}"],
            FixtureModules.Dependencies().FrameworkReferencesInDomain());
}

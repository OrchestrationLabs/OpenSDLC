using Microsoft.Extensions.Logging;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class DomainDependencyTests
{
    [Fact]
    public void DomainTypesUseNoFrameworkTypes() =>
        Violations.AssertNone(ProductionModules.Rules().FrameworkReferencesInDomain());

    [Fact]
    public void AFrameworkTypeInADomainIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesFramework).FullName} -> {typeof(ILogger).FullName}"],
            FixtureModules.Rules().FrameworkReferencesInDomain());

    [Fact]
    public void DomainTypesUseOnlyTheDomainAndContractsOfTheirModule() =>
        Violations.AssertNone(ProductionModules.Rules().OuterLayerReferencesInDomain());

    [Fact]
    public void AnOuterLayerInADomainIsReported() =>
        Assert.Equal(
            [
                $"{typeof(UsesApplication).FullName} -> {typeof(UsesOwnerContract).FullName}",
                $"{typeof(UsesInfrastructure).FullName} -> {typeof(TrespasserStore).FullName}",
            ],
            FixtureModules.Rules().OuterLayerReferencesInDomain());
}

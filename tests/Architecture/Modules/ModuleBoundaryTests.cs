using OpenSDLC.ArchitectureTests.Support;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;
using OpenSDLC.Modules.Projects.Contracts;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class ModuleBoundaryTests
{
    [Fact]
    public void TheHostShipsTheProjectsModule() =>
        Assert.Contains(typeof(ProjectId).Assembly.GetName().Name, ProductionModules.Roots);

    [Fact]
    public void ModulesUseOtherModulesOnlyThroughTheirContracts() =>
        Violations.AssertNone(ProductionModules.Dependencies().ReferencesPastContracts());

    [Fact]
    public void AReferencePastAnotherModulesContractsIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesOwnerRule).FullName} -> {typeof(OwnerRule).FullName}"],
            FixtureModules.Dependencies().ReferencesPastContracts());
}

using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class ModuleBoundaryTests
{
    [Fact]
    public void ModulesUseOtherModulesOnlyThroughTheirContracts() =>
        Violations.AssertNone(ProductionModules.Rules().ReferencesPastContracts());

    [Fact]
    public void AReferencePastAnotherModulesContractsIsReported() =>
        Assert.Equal(
            [
                $"{typeof(UsesOwnerModule).FullName} -> {typeof(OwnerModule).FullName}",
                $"{typeof(UsesOwnerRule).FullName} -> {typeof(OwnerRule).FullName}",
            ],
            FixtureModules.Rules().ReferencesPastContracts());
}

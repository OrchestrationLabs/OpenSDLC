using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Contracts;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class ContractsDependencyTests
{
    [Fact]
    public void TheContractsOfAModuleUseOnlyContractsInsideTheModule() =>
        Violations.AssertNone(ProductionModules.Rules().InnerReferencesInContracts());

    [Fact]
    public void AContractThatUsesTheDomainOfItsModuleIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesOwnDomain).FullName} -> {typeof(UsesFramework).FullName}"],
            FixtureModules.Rules().InnerReferencesInContracts());
}

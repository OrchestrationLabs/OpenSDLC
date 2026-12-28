using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Sources;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Contracts;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;
using Stray;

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

    [Fact]
    public void OnlyTheContractsAndTheRegistrationClassOfAModuleArePublic() =>
        Violations.AssertNone(ProductionModules.Rules().UnexpectedPublicTypes());

    [Fact]
    public void EveryTypeOfAModuleSitsUnderTheNamespaceOfItsAssembly() =>
        Violations.AssertNone(ProductionModules.Rules().TypesOutsideModuleNamespace());

    [Fact]
    public void ATypeOutsideTheNamespaceOfItsModuleIsReported() =>
        Assert.Equal([$"{typeof(Leak).FullName}"], FixtureModules.StrayModuleRules().TypesOutsideModuleNamespace());

    [Fact]
    public void APublicTypeThatIsNeitherAContractNorTheRegistrationClassIsReported() =>
        Assert.Equal(
            [$"{typeof(PublicRule).FullName}", $"{typeof(OwnerSetup).FullName}"],
            FixtureModules.Rules().UnexpectedPublicTypes());

    [Fact]
    public void TheContractsOfAModuleUseOnlyContractsInsideTheModule() =>
        Violations.AssertNone(ProductionModules.Rules().InnerReferencesInContracts());

    [Fact]
    public void AContractThatUsesTheDomainOfItsModuleIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesOwnDomain).FullName} -> {typeof(UsesFramework).FullName}"],
            FixtureModules.Rules().InnerReferencesInContracts());
}

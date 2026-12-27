using OpenSDLC.ArchitectureTests.Support;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;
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
            [$"{typeof(UsesOwnerRule).FullName} -> {typeof(OwnerRule).FullName}"],
            FixtureModules.Rules().ReferencesPastContracts());

    [Fact]
    public void OnlyTheContractsOfAModuleArePublic() =>
        Violations.AssertNone(ProductionModules.Rules().PublicTypesOutsideContracts());

    [Fact]
    public void EveryTypeOfAModuleSitsUnderTheNamespaceOfItsAssembly() =>
        Violations.AssertNone(ProductionModules.Rules().TypesOutsideModuleNamespace());

    [Fact]
    public void ATypeOutsideTheNamespaceOfItsModuleIsReported() =>
        Assert.Equal([$"{typeof(Leak).FullName}"], FixtureModules.StrayModuleRules().TypesOutsideModuleNamespace());

    [Fact]
    public void APublicTypeOutsideTheContractsIsReported() =>
        Assert.Equal([$"{typeof(PublicRule).FullName}"], FixtureModules.Rules().PublicTypesOutsideContracts());
}

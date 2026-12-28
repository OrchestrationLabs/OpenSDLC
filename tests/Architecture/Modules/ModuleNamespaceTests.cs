using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;
using Stray;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class ModuleNamespaceTests
{
    [Fact]
    public void EveryTypeOfAModuleSitsUnderTheNamespaceOfItsAssembly() =>
        Violations.AssertNone(ProductionModules.Rules().TypesOutsideModuleNamespace());

    [Fact]
    public void ATypeOutsideTheNamespaceOfItsModuleIsReported() =>
        Assert.Equal([$"{typeof(Leak).FullName}"], FixtureModules.StrayModuleRules().TypesOutsideModuleNamespace());
}

using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;
using Stray;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class AssemblyNamespaceTests
{
    [Fact]
    public void EveryTypeOfAModuleOrIntegrationSitsUnderTheNamespaceOfItsAssembly() =>
        Violations.AssertNone(ProductionModules.Rules().TypesOutsideAssemblyNamespace());

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ATypeOutsideTheNamespaceOfItsAssemblyIsReported(bool isIntegration) =>
        Assert.Equal(
            [$"{typeof(Leak).FullName}"],
            FixtureModules.StrayRules(isIntegration).TypesOutsideAssemblyNamespace());
}

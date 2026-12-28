using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Integrations;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class IntegrationDependencyTests
{
    [Fact]
    public void ModulesDoNotUseIntegrations() =>
        Violations.AssertNone(ProductionModules.Rules().ReferencesToIntegrations());

    [Fact]
    public void AModuleThatUsesAnIntegrationIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesIntegration).FullName} -> {typeof(PortAdapter).FullName}"],
            FixtureModules.Rules().ReferencesToIntegrations());

    [Fact]
    public void IntegrationsUseOnlyThePortsOfAModuleAndTheirTypes() =>
        Violations.AssertNone(ProductionModules.Rules().IntegrationReferencesPastPorts());

    [Fact]
    public void AnIntegrationThatReachesPastThePortsIsReported() =>
        Assert.Equal(
            [$"{typeof(ReachesOwnerRule).FullName} -> {typeof(OwnerRule).FullName}"],
            FixtureModules.Rules().IntegrationReferencesPastPorts());

    [Fact]
    public void TheRulesSeeEveryIntegrationProject() =>
        Assert.Equal(
            SourceFiles.IntegrationProjectNames(),
            ProductionModules.Integrations.Select(assembly => assembly.GetName().Name));
}

using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Integrations;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;
using OpenSDLC.Integrations.OfflineAgent;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class IntegrationDependencyTests
{
    [Fact]
    public void ModulesDoNotUseIntegrations() =>
        Violations.AssertNone(ProductionModules.Rules().ReferencesToIntegrations(ProductionModules.IntegrationsRoot));

    [Fact]
    public void AModuleThatUsesAnIntegrationIsReported() =>
        Assert.Equal(
            [$"{typeof(UsesIntegration).FullName} -> {typeof(PortAdapter).FullName}"],
            FixtureModules.Rules().ReferencesToIntegrations(FixtureModules.IntegrationsRoot));

    [Fact]
    public void TheRuleLooksWhereTheIntegrationsAre() =>
        Assert.StartsWith(
            $"{ProductionModules.IntegrationsRoot}.",
            typeof(OfflineAgentIntegration).Namespace,
            StringComparison.Ordinal);
}

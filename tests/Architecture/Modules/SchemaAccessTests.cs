using OpenSDLC.ArchitectureTests.Support;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class SchemaAccessTests
{
    [Fact]
    public void ModulesMapTablesOnlyInTheirOwnSchema() =>
        Violations.AssertNone(SchemaRules.TablesOutsideModuleSchema(ProductionModules.Assemblies, ProductionModules.Roots));

    [Fact]
    public void TheRuleSeesAModuleContext() =>
        Assert.NotEmpty(SchemaRules.Contexts(ProductionModules.Assemblies, ProductionModules.Roots));

    [Fact]
    public void ATableInAnotherSchemaIsReported() =>
        Assert.Equal(
            [
                $"{typeof(TrespasserDbContext).FullName}: {TrespasserDbContext.OwnerSchema}.{TrespasserDbContext.StolenTable}"
                + $" is outside schema {TrespasserDbContext.OwnSchema}",
            ],
            SchemaRules.TablesOutsideModuleSchema([typeof(FixtureModules).Assembly], FixtureModules.Roots));
}

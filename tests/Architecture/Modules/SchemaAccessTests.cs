using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Sources;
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
    public void AWholeTableAndASplitTableInAnotherSchemaAreReported() =>
        Assert.Equal(
            [Report(TrespasserDbContext.SplitTable), Report(TrespasserDbContext.StolenTable)],
            SchemaRules.TablesOutsideModuleSchema([typeof(FixtureModules).Assembly], FixtureModules.Roots));

    private static string Report(string table) =>
        $"{typeof(TrespasserDbContext).FullName}: {TrespasserDbContext.OwnerSchema}.{table}"
        + $" is outside schema {TrespasserDbContext.OwnSchema}";
}

using OpenSDLC.Modules.Projects.Application;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain.ValueObjects;
using OpenSDLC.UnitTests.Support.Fakes;

namespace OpenSDLC.UnitTests.Modules.Projects.Application;

public sealed class ProjectsApiTests
{
    private readonly FakeProjectStore _store = new();

    [Fact]
    public async Task AnAllowedNameIsStoredAndReturnedWithoutOuterSpaces()
    {
        var result = await Api().AddAsync(" Billing ", TestContext.Current.CancellationToken);

        var stored = Assert.Single(_store.Stored);
        Assert.Equal(new ProjectDetails(stored.Id, "Billing"), result.Project);
        Assert.Null(result.Refusal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ANameThatIsNotAllowedIsRefusedAndNothingIsStored(string? name)
    {
        var result = await Api().AddAsync(name, TestContext.Current.CancellationToken);

        Assert.Equal(AddProjectRefusal.NameNotAllowed, result.Refusal);
        Assert.Null(result.Project);
        Assert.Empty(_store.Stored);
    }

    [Fact]
    public async Task AStoredProjectIsFoundByItsId()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var added = await Api().AddAsync("Billing", cancellation);

        var found = await Api().FindAsync(added.Project!.Id, cancellation);

        Assert.Equal(added.Project, found);
    }

    [Fact]
    public async Task AnUnknownIdFindsNothing() =>
        Assert.Null(await Api().FindAsync(new ProjectId(Guid.Empty), TestContext.Current.CancellationToken));

    [Fact]
    public void TheNameLimitItPublishesIsTheDomainLimit() =>
        Assert.Equal(ProjectName.MaxLength, Api().MaxNameLength);

    private ProjectsApi Api() => new(_store);
}

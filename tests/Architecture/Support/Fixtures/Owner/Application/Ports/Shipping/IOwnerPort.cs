using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain.ValueObjects;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Application.Ports.Shipping;

/// <summary>A port of the Owner fixture module that an integration implements.</summary>
internal interface IOwnerPort
{
    OwnerId Id { get; }
}

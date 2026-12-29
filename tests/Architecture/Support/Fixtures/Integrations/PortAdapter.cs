using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Application.Ports.Shipping;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain.ValueObjects;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Integrations;

/// <summary>Allowed. It implements a port with the value object the port carries.</summary>
internal sealed class PortAdapter : IOwnerPort
{
    public OwnerId Id => new(1);
}

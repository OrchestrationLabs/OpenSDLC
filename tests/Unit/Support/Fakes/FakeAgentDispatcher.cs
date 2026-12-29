using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.UnitTests.Support.Fakes;

/// <summary>Shows the assignments it was given and runs none of them.</summary>
internal sealed class FakeAgentDispatcher : IAgentDispatcher
{
    public List<AgentAssignment> Assignments { get; } = [];

    public void Dispatch(RunId run, AgentAssignment assignment) => Assignments.Add(assignment);
}

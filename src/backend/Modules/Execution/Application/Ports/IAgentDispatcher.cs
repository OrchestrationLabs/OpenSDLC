using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Modules.Execution.Application.Ports;

/// <summary>Hands work to an agent in the background and records what the agent reports. Infrastructure implements it.</summary>
internal interface IAgentDispatcher
{
    void Dispatch(RunId run, AgentAssignment assignment);
}

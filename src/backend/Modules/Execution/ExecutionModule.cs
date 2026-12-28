using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Infrastructure.OfflineAgent;

namespace OpenSDLC.Modules.Execution;

/// <summary>Registers the Execution module in the host. Only the host uses it.</summary>
public static class ExecutionModule
{
    /// <summary>Adds the module with the offline agent, the only runtime so far.</summary>
    public static IServiceCollection AddExecutionModule(this IServiceCollection services) =>
        services.AddSingleton<IAgentRuntime, OfflineAgentRuntime>();
}

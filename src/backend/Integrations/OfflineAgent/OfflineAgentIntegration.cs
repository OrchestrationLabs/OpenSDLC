using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

namespace OpenSDLC.Integrations.OfflineAgent;

/// <summary>Registers the offline agent in the host. Only the host uses it.</summary>
public static class OfflineAgentIntegration
{
    /// <summary>Runs every assignment on the offline agent.</summary>
    public static IServiceCollection AddOfflineAgent(this IServiceCollection services) =>
        services.AddSingleton<IAgentRuntime, OfflineAgentRuntime>();
}

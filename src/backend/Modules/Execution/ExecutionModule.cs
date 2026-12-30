using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenSDLC.Modules.Execution.Application;
using OpenSDLC.Modules.Execution.Application.ApprovePlan;
using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.ReceiveMessage;
using OpenSDLC.Modules.Execution.Application.RecordAgentEvent;
using OpenSDLC.Modules.Execution.Application.RemoveRun;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Infrastructure.Dispatch;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;

namespace OpenSDLC.Modules.Execution;

/// <summary>Registers the Execution module in the host. Only the host uses it.</summary>
public static class ExecutionModule
{
    /// <summary>Adds the module. The host also registers an agent runtime and the clock.</summary>
    public static IServiceCollection AddExecutionModule(this IServiceCollection services)
    {
        services.AddSingleton<IRunStore, InMemoryRunStore>();
        services.AddSingleton<AgentEventRecorder>();
        services.AddSingleton<MessageReceiver>();
        services.AddSingleton<PlanApprover>();
        services.AddSingleton<RunRemover>();
        services.AddSingleton<AgentDispatcher>();
        services.AddSingleton<IAgentDispatcher>(provider => provider.GetRequiredService<AgentDispatcher>());
        services.AddSingleton<IHostedService>(provider => provider.GetRequiredService<AgentDispatcher>());
        services.AddSingleton<IExecutionApi, ExecutionApi>();
        return services;
    }
}

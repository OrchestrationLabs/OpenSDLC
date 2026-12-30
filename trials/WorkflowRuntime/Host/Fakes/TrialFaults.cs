using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>The faults that a separate process can play, by name.</summary>
public static class TrialFaults
{
    public const string ConnectionVariable = "TRIAL_CONNECTION";

    /// <summary>What a fake prints when it holds its handler open and the process can be killed.</summary>
    public const string Holding = "HOLDING";

    public static void Add(IServiceCollection services, string fault)
    {
        switch (fault)
        {
            case nameof(HangingAgent):
                services.AddSingleton<IAgent, HangingAgent>();
                break;
            case nameof(HangingAfterWorkAgent):
                services.AddSingleton<IAgent, HangingAfterWorkAgent>();
                break;
            case nameof(HangingWorkflowStore):
                services.AddSingleton<PostgresWorkflowStore>();
                services.AddSingleton<IWorkflowStore, HangingWorkflowStore>();
                break;
            case nameof(SilentAgent):
                services.AddSingleton<IAgent, SilentAgent>();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(fault), fault, "No such fault.");
        }
    }
}

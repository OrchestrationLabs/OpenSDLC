using JasperFx;
using JasperFx.CodeGeneration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Postgresql;
using Wolverine.RDBMS;

namespace OpenSDLC.Trials.WorkflowRuntime;

/// <summary>Builds a host on an existing database. A test starts one in its own process or in a separate one.</summary>
public static class TrialHost
{
    /// <summary>How often the host looks for scheduled messages that are due. Wolverine's default is five seconds, after a random first wait.</summary>
    public static readonly TimeSpan PollingTime = TimeSpan.FromSeconds(1);

    /// <param name="connection">A database that already has the trial's own tables.</param>
    /// <param name="replace">Registers fakes over the defaults.</param>
    /// <param name="ordered">Handles the messages of one run one at a time, instead of retrying conflicts.</param>
    public static IHost Build(string connection, Action<IServiceCollection>? replace = null, bool ordered = false)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connection));
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<AgentLedger>();
        builder.Services.AddSingleton<RemoteWork>();
        builder.Services.AddSingleton<RunReader>();
        builder.Services.AddSingleton<IWorkflowStore, PostgresWorkflowStore>();
        builder.Services.AddSingleton<IAgent, PromptAgent>();
        replace?.Invoke(builder.Services);
        builder.UseWolverine(options =>
        {
            Configure(options, connection);

            if (ordered)
            {
                HandleEachRunInOrder(options);
            }
        });
        return builder.Build();
    }

    private static void Configure(WolverineOptions options, string connection)
    {
        options.ApplicationAssembly = typeof(RunSaga).Assembly;
        options.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;
        options.PersistMessagesWithPostgresql(connection);
        options.AddSagaType<RunSaga>("runs");
        options.Durability.Mode = DurabilityMode.Solo;
        options.Durability.ScheduledJobFirstExecution = PollingTime;
        options.Durability.ScheduledJobPollingTime = PollingTime;
        options.Policies.UseDurableLocalQueues();
        options.PublishFaultEvents(includeExceptionMessage: false, includeStackTrace: false);
        options.OnException<ConcurrencyException>()
            .RetryWithCooldown(TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(250));
        options.OnException<DependencyUnavailableException>()
            .RetryWithCooldown(TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(100))
            .Then.MoveToErrorQueue();
    }

    private static void HandleEachRunInOrder(WolverineOptions options) => options.MessagePartitioning
        .UseInferredMessageGrouping()
        .PublishToPartitionedLocalMessaging("runs", 4, topology =>
        {
            topology.Message<StartRun>();
            topology.Message<ResumeRun>();
            topology.Message<AssignmentCompleted>();
            topology.Message<StageTimeout>();
            topology.Message<Fault<StartAssignment>>();
            topology.Message<Fault<AssignmentCompleted>>();
            topology.Message<Fault<StageTimeout>>();
            topology.Message<Fault<ResumeRun>>();
        });
}

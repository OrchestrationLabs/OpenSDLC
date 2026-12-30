using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenSDLC.Trials.WorkflowRuntime;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using Wolverine;

// Runs the trial in a process of its own, so that a test can kill it.
// Arguments: the fault to play, the id of a run to start on workflow version 1, and whether to handle it in order.
var connection = Environment.GetEnvironmentVariable(TrialFaults.ConnectionVariable)
    ?? throw new InvalidOperationException($"Set {TrialFaults.ConnectionVariable}.");
using var host = TrialHost.Build(connection, services => TrialFaults.Add(services, args[0]), bool.Parse(args[2]));
await host.StartAsync();
await host.Services.GetRequiredService<IMessageBus>().PublishAsync(new StartRun(Guid.Parse(args[1]), WorkflowVersion: 1));
await host.WaitForShutdownAsync();

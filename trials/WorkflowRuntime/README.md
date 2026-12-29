# Workflow runtime trial

[ADR 0002](../../docs/adr/0002-workflow-orchestration.md) · [Failure gates](../../openspec/changes/resume-approved-run/specs/approval-recovery/spec.md) · [Tasks](../../openspec/changes/resume-approved-run/tasks.md#trial)

One generic Wolverine saga runs the columns an operator published, on a real PostgreSQL. Every agent is a [fake](Host/Fakes). This is trial code: nothing under `src/` may reference it, and it goes away when the real saga lands in Execution.

## Reproduce

Docker must be running. From the repository root:

```sh
dotnet test --project trials/WorkflowRuntime/Tests
```

It takes about 30 seconds. CI runs it on Linux with the other tests.

## Result

Run on 2026-12-29 with Wolverine 7.4.3, PostgreSQL 18.6 and .NET 10 on Windows 11. All 20 cases passed in four rounds started at the same time.

| Gate | Interruption | State afterwards |
|---|---|---|
| [Operator-defined route](Tests/Routes/OperatorDefinedRouteTests.cs) | Three workflows published while one host runs | Each run follows its own version, in its order |
| [Killed mid-step](Tests/Gates/KilledMidStepTests.cs) | Process killed inside the agent's handler, and inside the saga's before it saved | A fresh host finishes the step once |
| [Silent agent](Tests/Gates/SilentAgentTests.cs) | The agent never replies | Paused with the reason, no later stage |
| [Message always fails](Tests/Gates/FailingMessageTests.cs) | The assignment, or its result, fails three deliveries | Paused once with the reason. The message is kept, and a replay gives its result to the paused run |
| [Simultaneous completions](Tests/Gates/SimultaneousCompletionTests.cs) | Two results load the same saga before either saves | One is retried. Both are recorded and the stage advances once |
| [Stale attempt](Tests/Gates/StaleAttemptTests.cs) | A reply and a timeout of an earlier attempt | Ignored, with the reason in the history |
| [Timeout across a restart](Tests/Gates/TimeoutAcrossRestartTests.cs) | Process killed while the timeout is pending, with the due time after or during the downtime | Fires once, within three seconds of the due time or the restart |

Each check was seen to fail. Without durable queues, conflict retries, the attempt check, fault handlers or the timeout, the matching test fails.

## What it showed

- **Delivery is at least once.** After a kill in the agent's handler the agent received the assignment twice. It started the work once because it knows the attempt ID. A real agent adapter must do the same.
- **Retries are not enough for many agents.** With 20 agents finishing together, some runs used up their retries and paused. Handling each run's messages in order removed every conflict. Stages with one agent do not need it.
- **Wolverine only accepts public handlers.** It ignores an internal saga, and refuses one that is registered by hand. Execution keeps such types internal today.
- **It needs newer packages.** Wolverine 7.4.3 brings Npgsql 11, which conflicts with two pinned `Microsoft.Extensions` packages. With both moved from 10.0.16 to 11.0.0 in a scratch copy, the 43 existing integration tests passed.

## Not tested

More than one host at a time, a real agent, a package upgrade during a wait, approvals and cancellation. The host looks for due timeouts one second after it starts and every second after that. By default Wolverine waits a random 0.5 to 5 seconds first and then looks every five, so a timeout can fire that much late.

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

Run on 2026-12-30 with Wolverine 7.4.3, PostgreSQL 18.6 and .NET 10 on Windows 11. All 30 cases passed in four rounds started at the same time.

| Gate | Interruption | State afterwards |
|---|---|---|
| [Operator-defined route](Tests/Routes/OperatorDefinedRouteTests.cs) | Three workflows published while one host runs, and one published while a run of an earlier version waits | Each run follows its own version, in its order |
| [Killed mid-step](Tests/Gates/KilledMidStepTests.cs) | Process killed before the agent's work, after it, and inside the saga's handler before it saved | A fresh host finishes the step once, and the work outside OpenSDLC is done once |
| [Silent agent](Tests/Gates/SilentAgentTests.cs) | The agent never replies | Paused with the reason, no later stage |
| [Message always fails](Tests/Gates/FailingMessageTests.cs) | The assignment, its result or a person's resume fails three deliveries | Paused once with the reason. The message is kept, and a replay gives its result to the paused run |
| [Simultaneous completions](Tests/Gates/SimultaneousCompletionTests.cs) | Two results load the same saga before either saves | One is retried. Both are recorded and the stage advances once |
| [Stale attempt](Tests/Gates/StaleAttemptTests.cs) | A reply, a timeout and a repeated resume of an earlier attempt | Ignored, with the reason in the history |
| | An assignment of an earlier attempt or of a finished run arrives late | No agent starts |
| [Duplicate assignment](Tests/Gates/DuplicateAssignmentTests.cs) | Eight deliveries of one assignment at the same moment | The work outside OpenSDLC is done once and the stage advances once |
| [Timeout across a restart](Tests/Gates/TimeoutAcrossRestartTests.cs) | Process killed while the timeout is pending, with the due time after or during the downtime | Fires once, within three seconds of the due time or the restart |

Each check was seen to fail. Without durable queues, conflict retries, ordered handling, the attempt check on results and on assignments, the agent check, the lock around the lookup, the pinned version, the lookup of earlier work, fault handlers or the timeout, the matching test fails.

## What it showed

- **Delivery is at least once.** After a kill in the agent's handler the agent received the assignment twice. Wolverine does not prevent double work. The fake prevents it by looking for the work of that attempt before doing it, one delivery at a time. Without the lock, simultaneous deliveries all find nothing and all do the work. A waiting delivery holds a database connection, so it must do its own queries on that one. With a second connection each, 20 deliveries blocked a pool of five. A real adapter must do the same, and the [OpenCode experiment](../../openspec/changes/integrate-opencode-runtime/tasks.md) must prove it.
- **Ignoring a late result is too late.** By then the agent has spent money and changed files. The handler therefore reads the saved run first and starts no agent for an attempt that is over. The attempt can still end right after that check, so stopping the earlier agent stays necessary. A paused run still accepts its current attempt, because replaying a failed assignment needs that.
- **Retries are not enough for many agents.** With 20 agents finishing together, some runs used up their retries and paused. Handling each run's messages in order removed the retries, which a test counts. Stages with one agent do not need it.
- **Wolverine only accepts public handlers.** It ignores an internal saga, and refuses one that is registered by hand. Execution keeps such types internal today.
- **It needs newer packages.** Wolverine 7.4.3 brings Npgsql 11, which conflicts with two pinned `Microsoft.Extensions` packages. With both moved from 10.0.16 to 11.0.0 in a scratch copy, the 43 existing integration tests passed.
- **Resume repeats the whole stage.** An unfinished stage starts all its agents again, also those that had finished. The [design](../../openspec/changes/resume-approved-run/design.md#run-saga) says what the real saga does instead.
- **Every message needs a fault handler.** A message without one can fail for good and leave its run waiting, with nothing on the board. A test now checks that each has one. If `StartRun` itself fails, no saga exists and nothing shows, so Execution must store the run before it sends `StartRun`.
- **Wolverine logs and stores exception messages.** Fault events carry only the type, but the log and the dead-letter table hold the full text. Our rule allows only the type for an agent's failure.
- **A healthy run shows ignored timeouts.** The timeout of a finished stage still arrives later, and the history records it as ignored. The board should not show it.
- **A run is one row, rewritten on every message.** It holds the whole history, so a long run gets slower. Keep the run events outside the saga.

## Not tested

More than one host at a time, a database outage, a real agent, a package upgrade during a wait, approvals and cancellation. The host looks for due timeouts one second after it starts and every second after that. By default Wolverine waits a random 0.5 to 5 seconds first and then looks every five, so a timeout can fire that much late.

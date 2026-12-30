# Recover interrupted agent work

## Context

[ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0003](../../../docs/adr/0003-opencode-integration.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Persist intent and the operation ID before dispatch. Save the session ID on acknowledgement. Inspect the workspace and recorded events on restart.
- Fence stale workers. If reconnect is unavailable, show the operation ID, timing and available changes for manual inspection before any replacement.

## Dispatch

- **Wolverine** — Save the accepted state change and its outgoing command in one PostgreSQL transaction through the [outbox](../../../docs/adr/0008-background-dispatch.md). Roll back both on failure. Build no outbox worker or lease table.
- Give every command, reply and timeout a unique operation key and the stage attempt ID. Commit before calling the adapter. Recheck cancellation, permissions, revision and budget before starting.
- Save the acknowledgement and session ID. Ignore a message whose attempt ID is not current. Deduplicate deliveries by operation key. Let one delivery at a time look up and create the session of an operation, because a lookup without a lock lets two find nothing. Durable delivery alone cannot prevent an external edit.
- Set retry policies per exception type. Retry only known-safe failures with bounded backoff. After a crash, inspect the previous operation before another attempt. Pause ambiguous, timed-out or dead-lettered work for inspection. Keep redacted failures visible and replayable.
- **Temporal fallback** — Use workflow history, signals and activities for durable dispatch. Keep the outbox only when a local transaction must reliably signal the workflow. Use the same operation IDs, permission checks and reconciliation.
- The run saga owns waits and routing. Apply optimistic concurrency to local commands. Avoid a second scheduler.

## Stuck runs

- A human wait is a pending approval, a required question, a Manual result or a pause awaiting Resume.
- Every wait schedules a timeout unless it is an open human wait. A human wait may add a timeout, which grants nothing.
- An unfinished run has a message in flight, a scheduled timeout or an open human wait. A scheduled check pauses any run with none of the three and shows the reason. Run the check as a durable scheduled message, not a second scheduler.
- The v0.2 [Supervisor](../supervise-runs/design.md) applies the same rule across runs.

# Recover interrupted agent work

## Context

[ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0003](../../../docs/adr/0003-opencode-integration.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Persist intent and the operation ID before dispatch. Save the session ID on acknowledgement. Inspect the workspace and recorded events on restart.
- Fence stale workers. If reconnect is unavailable, show the operation ID, timing and available changes for manual inspection before any replacement.

## Dispatch

- In one PostgreSQL transaction, persist the accepted state change and an outbox row with a unique operation key. Roll back both on failure.
- A .NET BackgroundService claims due work in a short transaction with a lease. Commit before calling the adapter. Recheck cancellation, permissions, revision and budget before starting.
- Save the acknowledgement and session ID. Reject updates from expired leases. Deduplicate deliveries by operation key. A lease alone cannot prevent an external edit.
- After a crash, inspect the previous operation before reclaiming it. Retry only known-safe failures with bounded backoff. Pause ambiguous or exhausted work for inspection. Keep redacted failures visible.
- Execution owns waits. An optional adapter signals timer expiry. The worker delivers commands. Keep run state in PostgreSQL and use optimistic concurrency for conflicting commands. No separate scheduler, actor framework, Redis or RabbitMQ is required for the initial design.

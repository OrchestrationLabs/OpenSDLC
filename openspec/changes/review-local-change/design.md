# Review one tested local change on the board

## Context

[ADR 0001](../../../docs/adr/0001-modular-monolith.md) · [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0005](../../../docs/adr/0005-human-in-the-loop.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Start with a linear route. Store workflow and profile revisions per run. Restore the timeline from persisted events on refresh.
- Use the [approval recovery](../resume-approved-run/proposal.md) and [isolated workspace](../isolate-agent-workspaces/proposal.md) contracts. Keep plan review mandatory in the demo.

## API and events

| Request | Behaviour |
|---|---|
| POST /work-items/{id}/moves | Validate and update position only. Return column and position revision. |
| POST /work-items/{id}/runs | Freeze base SHA and workflow version. Return run ID and initial status. |
| GET /runs/{id} | Return stage, projection revision, artifact references, permitted actions and last event sequence. |
| POST /approvals/{id}/decisions | Accept a decision, reason and evidence hash. Reject stale or previously resolved requests. |
| POST /runs/{id}/cancel | Stop scheduling and request cancellation of in-flight operations. |
| GET /runs/{id}/events?after=42 | Replay events in run sequence order after reconnect. |

- Authorize writes and require a command ID and expected revision. Return the original response on retry. Reject conflicting reuse. Allow one active run per card.
- Save each event’s ID, run, sequence, time, actor, correlation ID and typed payload before notifying clients. Ignore duplicates and fetch missed events without repeating work.
- Save outgoing commands before sending. Execution tracks external operations. Elsa tracks waits and timers. Reuse the same operation key for delivery retries of a run, stage, assignment and attempt. A deliberate revision starts a new attempt.
- Save the session ID promptly. If a worker disappears, expire its lease, block further writes and inspect the original work before retrying.
- On cancellation, stop scheduling, request a stop and ignore late success. Quarantine uncertain workspaces.
- Pause at quota limits until explicit resumption. Never switch silently to paid usage. If protected files change, keep the patch and reassess risk before integration.

See [card movement](../separate-card-movement/design.md), [card conversations](../human-agent-collaboration/design.md) and [outbox delivery](../recover-interrupted-execution/design.md#dispatch).

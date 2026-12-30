# Review one tested local change on the board

## Context

[ADR 0001](../../../docs/adr/0001-modular-monolith.md) · [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0005](../../../docs/adr/0005-human-in-the-loop.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Start with a linear route. Store workflow and profile revisions per run. Restore the timeline from persisted events on refresh.
- Phase 0 uses the in-process fake and a synthetic base revision. It needs no external runtime, sandbox or repository.
- In v0.1 use the [approval recovery](../resume-approved-run/proposal.md) and [isolated workspace](../isolate-agent-workspaces/proposal.md) contracts. Require approval at the Planning exit gate in its thread. A Manual stage has its own column and waits for a human result without starting an agent.

## API and events

| Request | Behaviour |
|---|---|
| POST /boards/{id}/order | Sort idle cards only. Never change stage or schedule work. |
| POST /runs/{id}/commands | Confirm a named command against a target stage and expected revision. A drag sends nothing. |
| POST /work-items/{id}/runs | Start the named [ready revision](../add-backlog/design.md#start). Freeze base SHA and workflow version. Return run ID and initial status. |
| GET /runs/{id} | Return stage, projection revision, artifact references, permitted actions and last event sequence. |
| POST /runs/{id}/stages/{stageRunId}/messages | Accept a note, instruction or correlated answer for an authorized attempt. Decisions require their own command. |
| POST /approvals/{id}/decisions | Accept a decision, reason and evidence hash. Reject stale or previously resolved requests. |
| POST /runs/{id}/cancel | Stop scheduling and request cancellation of in-flight operations. |
| GET /boards/{id}/events?after=12 | One SSE stream per board for column changes and card summaries. Exclude thread content. |
| GET /runs/{id}/patch?revision=7&hash=... | Reject stale hashes, reauthorize and download the screened revision as a .patch file with its base commit in the response and UI. |
| GET /runs/{id}/events?after=42 | Request text/event-stream for SSE or JSON for bounded replay. Both read the same persisted sequence. |

- Authorize writes and require a command ID and expected revision. Return the original response on retry. Reject conflicting reuse. Allow one active run per card.
- Push server-sent events (SSE) over the existing events endpoint. Use one board connection and one detail stream only for the open run. Close it on selection change. Each stream has its own persisted sequence and SSE ID. Never mix cursors. On reconnect use Last-Event-ID, falling back to the after cursor. Replay later entries then tail from the same cursor. Never skip a commit between replay and live delivery.
- Check project access on connect and each delivery. Close on revocation. Keep writes on authenticated POST endpoints. Never put credentials in the event URL.
- Send only complete agent messages. Buffer chunks in bounded memory until message end, then redact across chunk boundaries before logging, persistence or delivery. Drop oversized, incomplete or unsafe text and emit a safe placeholder.
- Save each event’s ID, run, sequence, time, actor, correlation ID and typed payload before notifying clients. Ignore duplicates and fetch missed events without repeating work.
- Save outgoing commands before sending. The run saga owns waits. Execution tracks external operations. Reuse the same operation key for delivery retries of a run, stage, assignment and attempt. A deliberate revision starts a new attempt.
- Save the session ID promptly. If a worker disappears, let its wait time out, block further writes and inspect the original work before retrying.
- On cancellation, stop scheduling, request a stop and ignore late success. Quarantine uncertain workspaces.
- Pause at quota limits until explicit resumption. Never switch silently to paid usage. If protected files change, keep the patch and reassess risk before integration.

See [board projection](../project-board-from-runs/design.md), [card conversations](../human-agent-collaboration/design.md) and [command delivery](../recover-interrupted-execution/design.md#dispatch).

# Defer Orleans and Akka.NET

**ADR 0009 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [OpenSpec](../../openspec/changes/recover-interrupted-execution/proposal.md)

- **Decision** — Let the [run saga](0002-workflow-orchestration.md) coordinate each run. Serialize conflicting updates with revision checks and typed commands.
- **Why** — Actors can simplify per-run coordination but still need persistence and external recovery. Orleans was reconsidered in December 2026 and declined. By default a grain's saved state and its outgoing calls do not commit together. Runs are few, slow and audited, not many fast in-memory entities. Agents run in OpenCode inside sandboxes, so grains would only proxy them. Avoid another runtime while one host suffices.
- **Check** — Measure contention, active sessions and queue delay. Revisit distributed actors if coordination across hosts becomes a bottleneck.

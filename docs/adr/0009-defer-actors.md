# Defer Orleans and Akka.NET

**ADR 0009 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [OpenSpec](../../openspec/changes/recover-interrupted-execution/proposal.md)

- **Decision** — Keep state per run in PostgreSQL. Serialize conflicting updates with revision checks and typed commands.
- **Why** — Actors can simplify per-run coordination but still need persistence and external recovery. Avoid another runtime while one host suffices.
- **Check** — Measure contention, active sessions and queue delay. Revisit distributed actors if coordination across hosts becomes a bottleneck.

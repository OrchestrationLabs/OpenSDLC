# Should Elsa handle waits and timers?

**ADR 0002 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/resume-approved-run/tasks.md)

- **Decision** — Give Elsa two developer-days for waits and timers only. Execution owns routing and persisted state.
- **Why** — If any gate fails or time expires, use PostgreSQL run, stage run and wait rows for v0.1. Revisit at parallel joins in v0.2.
- **Check** — Survive upgrade and republish. Concurrent approvals must consume the wait and enqueue one continuation in one transaction. Read state without Elsa and keep its types inside the adapter.

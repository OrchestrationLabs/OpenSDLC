# Deliver commands reliably

**ADR 0008 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [OpenSpec](../../openspec/changes/recover-interrupted-execution/proposal.md)

- **Decision** — With Elsa, a .NET BackgroundService drains the PostgreSQL outbox. With Temporal use durable activities and signals, retaining an outbox only for database handoffs outside workflow history.
- **Why** — Avoid two retry schedulers. In-memory queues lose work on restart. Revisit Hangfire only for independent jobs.
- **Check** — Race workers and crash around delivery. Deduplicate by operation ID and reconcile uncertain edits before retry.

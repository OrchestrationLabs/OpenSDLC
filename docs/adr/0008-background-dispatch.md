# Deliver commands reliably

**ADR 0008 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [OpenSpec](../../openspec/changes/recover-interrupted-execution/proposal.md)

- **Decision** — Use Wolverine's transactional inbox and outbox on PostgreSQL. Build no outbox worker or lease table. Keep operation IDs and reconcile uncertain external edits before any retry. If the [runtime trial](0002-workflow-orchestration.md) falls back to Temporal, use durable activities and signals, retaining an outbox only for database handoffs outside workflow history.
- **Why** — Avoid two retry schedulers. In-memory queues lose work on restart. Durable delivery cannot tell whether an agent already applied an edit. Revisit Hangfire only for independent jobs.
- **Check** — Race handlers and crash around delivery. Set retry policies per exception type and rely on no default. A dead-lettered message pauses its run with the reason shown. Deduplicate by operation ID and reconcile uncertain edits before retry.

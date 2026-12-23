# Deliver work from a PostgreSQL outbox

**ADR 0008 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [OpenSpec](../../openspec/changes/recover-interrupted-execution/proposal.md)

- **Decision** — Try a .NET BackgroundService that drains the PostgreSQL outbox. Execution owns the wait record. Elsa is a candidate timer adapter.
- **Why** — In-memory queues lose work on restart. Hangfire adds a second retry policy. Reconsider it if independent scheduling or job operations grow.
- **Check** — Crash before and after sending. Race two workers. Confirm one logical operation and pause on uncertain edits.

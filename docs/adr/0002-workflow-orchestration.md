# How does a workflow wait through a restart?

**ADR 0002 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/resume-approved-run/specs/approval-recovery/spec.md)

- **Decision** — Try Elsa with PostgreSQL. Save the workflow version and review checkpoint before showing the approval button.
- **Why** — A custom engine needs its own recovery logic. A separate service adds setup. With Elsa we must verify upgrades preserve pending reviews.
- **Check** — Pause on v2, publish v3, upgrade and restart. Submit the same approval twice concurrently. Only one v2 assignment should start.

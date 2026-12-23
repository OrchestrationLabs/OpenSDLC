# Limit Supervisor authority

**ADR 0010 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/supervise-runs/design.md)

- **Decision** — Use a deterministic watchdog over scoped events. No model in v0.2. Allow only Pause in v0.2. The maximum proposal set is Pause, Ask human, Request revision and Raise risk.
- **Why** — Use the same server policy as human commands. A model cannot approve, raise limits, lower risk, change routes or assign workers.
- **Check** — Reject out-of-scope, stale and forbidden proposals. Replay one observation and count at most one pause.

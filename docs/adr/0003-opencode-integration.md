# What if OpenCode starts work and the connection drops?

**ADR 0003 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/recover-interrupted-execution/specs/dispatch-recovery/spec.md)

- **Decision** — Save an operation ID before calling OpenCode. Save the session ID on receipt. After a disconnect, inspect the session and workspace before retrying.
- **Why** — A lost reply can hide a completed edit. A CLI process is harder to reconnect to. Direct model calls require us to manage tools and sessions.
- **Check** — Drop replies before and after saving the session ID. Verify cancellation and one patch. If the original attempt is uncertain, pause for review.

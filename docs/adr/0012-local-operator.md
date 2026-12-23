# Use one authenticated local operator

**ADR 0012 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/authenticate-local-operator/tasks.md)

- **Decision** — Bind to loopback. Authenticate one local operator with a per-install secret exchanged for a revocable session. Require origin and CSRF checks on writes.
- **Why** — One operator owns the v0.1 inbox. Named teams can wait. Workers and observers have separate restricted roles and cannot inherit the session.
- **Check** — Reject anonymous and cross-origin writes, revoke streams and pending actions on logout, and audit decisions by operator ID.

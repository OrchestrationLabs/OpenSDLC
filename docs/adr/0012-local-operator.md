# Use one authenticated local operator

**ADR 0012 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/authenticate-local-operator/tasks.md)

- **Decision** — Bind to loopback. Authenticate one local operator with a per-install secret exchanged for a revocable session. Require origin and CSRF checks on writes.
- **Why** — OpenSDLC is a simple open source tool that one person runs. User accounts, roles and teams are out of scope, because they would add rules to every command. Workers and observers have their own restricted access and cannot inherit the session.
- **Check** — Reject anonymous and cross-origin writes, revoke streams and pending actions on logout, and audit decisions by operator ID.

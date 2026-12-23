# Choose the workflow engine

**ADR 0002 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/resume-approved-run/tasks.md)

- **Decision** — Try [Elsa](https://github.com/elsa-workflows/elsa-core) first. The engine executes published routes and owns durable waits. OpenSDLC enforces policy, records approvals and projects engine events onto a read-only board.
- **Why** — Elsa runs in process without another service. [Temporal](https://github.com/temporalio/temporal) has broader adoption but needs a server. Both use MIT licenses. Exclude a custom engine.
- **Check** — Test runtime columns, version pinning, restart and upgrade of both waits, competing approvals and cancellation. Give Elsa two developer-days. If any gate fails or time runs out before all pass, count the trial as failed and move to Temporal. Record results here before deciding.

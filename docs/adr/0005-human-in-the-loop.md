# What exactly does a person approve?

**ADR 0005 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Tests](../ROADMAP.md#acceptance-checks)

- **Decision** — Approve one action on the exact revision and evidence shown. If either changes, show the difference and ask again.
- **Why** — Policy can allow routine work to continue. Agent confidence cannot grant permission. Forbidden actions stay blocked even with human approval.
- **Check** — Approve revision A, replace it with B and replay the old approval. B must stay paused. A double click must never start work twice.

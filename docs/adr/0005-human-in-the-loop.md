# What exactly does a person approve?

**ADR 0005 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/review-local-change/specs/local-review/spec.md)

- **Decision** — Only an explicit decision approves one action on the exact revision and evidence shown. [Feedback](../../openspec/changes/human-agent-collaboration/proposal.md) answers questions or requests revisions. If either changes, show the difference and ask again.
- **Why** — Policy can allow routine work to continue. Agent confidence cannot grant permission. Forbidden actions stay blocked even with human approval.
- **Check** — Approve revision A, replace it with B and replay the old approval. B must stay paused. Neither a chat reply nor a double click can start extra work.

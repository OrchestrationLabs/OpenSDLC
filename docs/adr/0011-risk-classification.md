# Classify risk outside the model

**ADR 0011 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/classify-risk/design.md)

- **Decision** — Pin rules per run. Evaluate paths, change size and checks at planning and on the diff. Keep the higher risk. Agents can only raise it.
- **Why** — Model confidence is insufficient. New stricter restrictions still apply. Unknown evidence pauses work and denial wins.
- **Check** — Exercise glob matches, threshold boundaries, missing checks, escalation and timeout without approval.

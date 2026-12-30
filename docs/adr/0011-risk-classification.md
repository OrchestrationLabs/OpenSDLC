# Classify risk outside the model

**ADR 0011 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/classify-risk/design.md)

- **Decision** — Pin rules per run. At planning and on the diff, rate the damage (area, kind of edit, reach, undo) and the chance of a mistake (difficulty, proof, size, surprise, history). A table combines them, and the level is never below the damage. Agents can only raise the level.
- **Why** — Size misleads: one line can remove a permission check or delete data. A weighted score would let a good answer hide a bad one and is hard to explain. Published studies found size a weak signal and a model alone unreliable ([sources](../../openspec/changes/classify-risk/design.md#what-others-found)). New stricter restrictions still apply. Unknown evidence pauses work and denial wins.
- **Check** — Rate a set of known changes and miss no dangerous one-line change. Let a person check a random tenth of what continued without review. Exercise glob matches, threshold boundaries, missing checks, escalation and timeout without approval.

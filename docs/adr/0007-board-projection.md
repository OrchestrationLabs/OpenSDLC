# Project run state onto the board

**ADR 0007 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/project-board-from-runs/design.md)

- **Decision** — Use one column per stage and one status per card. Two built-in [system columns](../../openspec/changes/add-backlog/design.md#system-columns) are no stages: the Backlog holds cards without a run and Closed holds cards whose run ended. Inspect history in the panel. Dragging only previews a command with Cancel selected.
- **Why** — A second position can disagree with the run. Only confirmed commands or authorized transitions may schedule work.
- **Check** — Cancel a drag and race confirmation against progress. Verify zero extra dispatches, token use or lost reviews.

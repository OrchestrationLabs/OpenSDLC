# Separate card movement from execution

**ADR 0007 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [OpenSpec](../../openspec/changes/separate-card-movement/proposal.md)

- **Decision** — Save board position separately. Only an execution command or authorized workflow transition can schedule work.
- **Why** — Dragging a card to inspect a plan must not spend tokens, reset reviews or rerun agents. Show both positions.
- **Check** — Move a paused card back and forward. Verify zero dispatches and unchanged evidence. Refuse unsafe moves.

# Review one tested local change on the board

## Context

[ADR 0001](../../../docs/adr/0001-modular-monolith.md) · [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0005](../../../docs/adr/0005-human-in-the-loop.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Start with a linear route. Store workflow and profile revisions per run. Restore the timeline from persisted events on refresh.
- Use the [approval recovery](../resume-approved-run/proposal.md) and [isolated workspace](../isolate-agent-workspaces/proposal.md) contracts. Keep plan review mandatory in the demo.

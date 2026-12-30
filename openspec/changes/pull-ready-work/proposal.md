# Pull ready work automatically

**Proposed · v0.2** · [Design](design.md) · [Decision](../../../docs/adr/0015-automatic-pull.md) · [Tasks](tasks.md)

Scenarios: [Automatic pull](specs/automatic-pull/spec.md) · [Work intake](specs/work-intake/spec.md)

## Why

In v0.1 a person starts every card. A software factory keeps working through released cards while that person reviews results, and it takes in work that others report.

## What Changes

- Start ready cards in order while the board has a free slot and budget.
- Import chosen GitHub issues into the [Backlog](../add-backlog/proposal.md).
- Let a read-only triage agent suggest type, priority, size, duplicates and a workflow. A person still releases each card.

## Capabilities

### New Capabilities

- `automatic-pull` — Start ready cards within limits.
- `work-intake` — Import and triage new work.

## Impact

[Board](../../../docs/PRODUCT.md#the-backlog) · [GitHub](../../../docs/INTEGRATIONS.md#github) · [Risk rules](../classify-risk/design.md) · [Settings](../add-settings/design.md) · [Roadmap](../../../docs/ROADMAP.md#later-milestones)

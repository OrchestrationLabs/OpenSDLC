# Move cards without running agents

v0.1 proposal · [Scenarios](specs/card-movement/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

Looking back at a plan should never spend tokens or silently repeat an edit.

## What Changes

Project the current stage onto the board. A drag can offer a command. Only confirmation can submit it. [Result reuse](../reuse-stage-results/proposal.md) applies independently.

## Capabilities

### New Capabilities

- `card-movement` — Move cards without running agents.

## Impact

[Board](../../../docs/PRODUCT.md) · [Architecture](../../../docs/ARCHITECTURE.md) · [Decision](../../../docs/adr/0007-card-movement.md)

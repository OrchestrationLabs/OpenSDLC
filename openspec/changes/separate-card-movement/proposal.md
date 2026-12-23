# Move cards without running agents

v0.1 proposal · [Scenarios](specs/card-movement/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

Looking back at a plan should never spend tokens or silently repeat an edit.

## What Changes

Separate position from progress. Show both on the card. Reuse valid work and offer explicit actions for revisions and reruns. Configurable entry policies come later.

## Capabilities

### New Capabilities

- `card-movement` — Move cards without running agents.

## Impact

[Board](../../../docs/PRODUCT.md) · [Architecture](../../../docs/ARCHITECTURE.md) · [Decision](../../../docs/adr/0007-card-movement.md)

# Link cards that belong together

**Proposed · v0.2** · [Design](design.md) · [Scenarios](specs/card-links/spec.md) · [Tasks](tasks.md)

## Why

[Automatic pull](../pull-ready-work/proposal.md) knows only priority and order. It could start the refunds page before the refunds API exists, or let two agents change the same files at once.

## What Changes

- **Waits for** — A card starts only after the change of another card is in the code it starts from.
- **Part of** — A goal is split into cards and shows how many are done.
- **Overlap** — The board warns when two runs will change the same files.
- **Created from** — A card shows who created it and which card led to it.

Build the first link before automatic pull.

## Capabilities

### New Capabilities

- `card-links` — Order, group and separate related cards.

## Impact

[Product](../../../docs/PRODUCT.md#links-between-cards) · [Backlog](../add-backlog/design.md) · [Automatic pull](../pull-ready-work/design.md#pull) · [Settings](../add-settings/design.md) · [Roadmap](../../../docs/ROADMAP.md#later-milestones)

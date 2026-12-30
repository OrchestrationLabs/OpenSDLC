# Collect work in a backlog

**Proposed · v0.1** · [Design](design.md) · [Backlog scenarios](specs/backlog/spec.md) · [System column scenarios](specs/system-columns/spec.md) · [Tasks](tasks.md)

## Why

A board that only shows started work has no place for the next piece. People keep that list elsewhere and can start the same work twice.

## What Changes

Give every board two system columns. The Backlog comes first, Closed comes last, and the columns of the workflow stand between them. A person adds a card, marks it ready and starts it. System columns look different from the columns a user designs. [Pulling ready cards automatically](../pull-ready-work/proposal.md) follows in v0.2.

## Capabilities

### New Capabilities

- `backlog` — Collect, order and start work from the first column.
- `system-columns` — Tell built-in columns apart from workflow columns.

## Impact

[Board](../../../docs/PRODUCT.md#the-backlog) · [Board projection](../project-board-from-runs/design.md) · [Roadmap](../../../docs/ROADMAP.md#v01)

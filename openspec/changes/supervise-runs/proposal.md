# Observe stalled runs and propose a pause

**Proposed · v0.2** · [Design](design.md) · [Scenarios](specs/run-oversight/spec.md) · [Tasks](tasks.md)

## Why

A stage can look healthy while the whole run repeats or burns its remaining budget.

## What Changes

Use a deterministic watchdog to monitor permitted runs across a board. Start with observe-and-pause only. Keep worker assignment inside the stage.

## Capabilities

### New Capabilities

- `run-oversight` — Observe stalled runs and propose a pause.

## Impact

[Architecture](../../../docs/ARCHITECTURE.md) · [Roadmap](../../../docs/ROADMAP.md)

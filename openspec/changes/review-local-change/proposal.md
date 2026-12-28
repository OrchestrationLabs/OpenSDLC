# Review one tested local change on the board

Phase 0 demo · v0.1 extension · [Scenarios](specs/local-review/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

A developer needs to follow one card from report to evidence without publishing code.

## What Changes

First demonstrate two columns and a simulated patch with the [offline agent](../../specs/offline-agent/spec.md). In v0.1 connect the [board](../../../docs/PRODUCT.md) to a single repository and one agent per automated stage. Exclude remote branches, PRs and merges.

## Capabilities

### New Capabilities

- `local-review` — Review one tested local change on the board.

## Impact

[Roadmap](../../../docs/ROADMAP.md) · [ADR 0001](../../../docs/adr/0001-modular-monolith.md) · [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0005](../../../docs/adr/0005-human-in-the-loop.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md)

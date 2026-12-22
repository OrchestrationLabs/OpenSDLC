# Keep agent edits outside the original checkout

Phase 0 proposal · [Scenarios](specs/workspace-isolation/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

An isolated working directory alone cannot protect host files or credentials.

## What Changes

Run edits and test children in a disposable sandbox. Exclude production access.

## Capabilities

### New Capabilities

- `workspace-isolation` — Keep agent edits outside the original checkout.

## Impact

[Roadmap](../../../docs/ROADMAP.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md)

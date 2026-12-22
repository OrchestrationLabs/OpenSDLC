# Recover interrupted agent work

Phase 0 proposal · [Scenarios](specs/dispatch-recovery/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

The host can crash after OpenCode starts editing but before it acknowledges the request.

## What Changes

Exercise the Elsa to OpenCode boundary. Keep approval delivery in the [separate proposal](../resume-approved-run/proposal.md).

## Capabilities

### New Capabilities

- `dispatch-recovery` — Recover interrupted agent work.

## Impact

[Roadmap](../../../docs/ROADMAP.md) · [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0003](../../../docs/adr/0003-opencode-integration.md)

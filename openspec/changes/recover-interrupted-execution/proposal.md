# Recover interrupted agent work

v0.1 proposal · [Scenarios](specs/dispatch-recovery/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

The host can crash after OpenCode starts editing but before it acknowledges the request.

## What Changes

Exercise the Execution to OpenCode boundary with [durable delivery](design.md#dispatch). Detect and pause [stuck runs](design.md#stuck-runs). Keep approval delivery in the [separate proposal](../resume-approved-run/proposal.md).

## Capabilities

### New Capabilities

- `dispatch-recovery` — Recover interrupted agent work.

## Impact

[Roadmap](../../../docs/ROADMAP.md) · [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0003](../../../docs/adr/0003-opencode-integration.md)

[Background dispatch](../../../docs/adr/0008-background-dispatch.md) · [Actor trade-offs](../../../docs/adr/0009-defer-actors.md)

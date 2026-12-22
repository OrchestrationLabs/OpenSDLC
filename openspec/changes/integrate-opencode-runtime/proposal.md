# Run a restricted OpenCode session

Phase 0 proposal · [Scenarios](specs/agent-session/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

We need evidence that an agent can stream progress, stop safely and return a reviewable patch.

## What Changes

Compare a fake adapter and one authorized live session. Exclude restart recovery and automatic provider switching.

## Capabilities

### New Capabilities

- `agent-session` — Run a restricted OpenCode session.

## Impact

[Roadmap](../../../docs/ROADMAP.md) · [ADR 0003](../../../docs/adr/0003-opencode-integration.md) · [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md)

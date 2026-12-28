# Run a fake agent offline

Phase 0 · [Scenarios](specs/offline-agent/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

Developers need a way to exercise the agent contract before choosing a provider.

## What Changes

Run a scripted two-stage assignment through the local UI and a test harness without credentials, network calls or repository edits. Defer live execution and workflow recovery to v0.1.

## Capabilities

### New Capabilities

- `offline-agent` — Return predictable events and a proposed patch, or cancel the assignment.

## Impact

[Roadmap](../../../../docs/ROADMAP.md) · [ADR 0001](../../../../docs/adr/0001-modular-monolith.md) · [ADR 0004](../../../../docs/adr/0004-provider-agnostic-agent-runtime.md)

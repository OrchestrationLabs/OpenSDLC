# Reproduce PAY-42 offline

Phase 0 proposal · [Scenarios](specs/payment-replay/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

A repeatable failure lets us judge a patch independently of the agent that wrote it.

## What Changes

Provide a synthetic failing example, a deterministic fake and an independent replay check. No real payment data or paid calls.

## Capabilities

### New Capabilities

- `payment-replay` — Reproduce PAY-42 offline.

## Impact

[Roadmap](../../../docs/ROADMAP.md) · [ADR 0001](../../../docs/adr/0001-modular-monolith.md) · [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md)

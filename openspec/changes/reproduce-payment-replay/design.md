# Reproduce PAY-42 offline

## Context

[ADR 0001](../../../docs/adr/0001-modular-monolith.md) · [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Keep the faulty baseline separate from the expected patch. Run checks in clean copies.
- Use the same assignment, operation ID, event, cancellation and result contracts as the live adapter. Label fake results.

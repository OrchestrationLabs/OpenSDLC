# Run a restricted OpenCode session

## Context

[ADR 0003](../../../docs/adr/0003-opencode-integration.md) · [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Pin the runtime and verify [provider access](../../../docs/INTEGRATIONS.md#provider-access) first. Run OpenCode inside the sandbox. Only its gateway may attach credentials to approved requests.
- Map provider events to the shared contract. Keep session IDs and sanitized diagnostics. Separate fake and live results.

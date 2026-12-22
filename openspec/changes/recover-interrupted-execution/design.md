# Recover interrupted agent work

## Context

[ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) · [ADR 0003](../../../docs/adr/0003-opencode-integration.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Persist intent and the operation ID before dispatch. Save the session ID on acknowledgement. Inspect the workspace and recorded events on restart.
- Fence stale workers. If reconnect is unavailable, show the operation ID, timing and available changes for manual inspection before any replacement.

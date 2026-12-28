# Start OpenSDLC locally

[Tasks](tasks.md) · [Scenarios](specs/local-development/spec.md) · [Design](design.md)

## Why

Both contributors need to build, test and start the same stack from a clean checkout.

## What Changes

Start the API and UI in parallel. Connect them through Aspire and verify the build in CI. Leave board interactions and live agents for v0.1.

## Capabilities

### New Capabilities

- `local-development` — Start the app locally and check changes without provider credentials.

## Impact

[Phase 0](../../../docs/ROADMAP.md#phase-0) · [Module boundaries](../../../docs/adr/0001-modular-monolith.md) · [Module structure](../../../docs/adr/0014-module-structure.md) · [Offline agent](../../specs/offline-agent/spec.md)

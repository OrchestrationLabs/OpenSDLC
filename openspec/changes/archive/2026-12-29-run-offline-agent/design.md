# Run a fake agent offline

## Context

[ADR 0001](../../../../docs/adr/0001-modular-monolith.md) · [ADR 0004](../../../../docs/adr/0004-provider-agnostic-agent-runtime.md) · [Architecture](../../../../docs/ARCHITECTURE.md)

## Decisions

- Use synthetic input and an in-memory patch. Verify the patch separately on a fresh fixture.
- Use the same assignment, operation ID, event, cancellation and result contracts as the live adapter. Label fake results.

## Optional example

[PAY-42](../../../../docs/PRODUCT.md#walkthrough) illustrates an independent patch check. The faulty fixture sends two notifications for two deliveries of event A. Apply the patch to a clean copy and replay A, A, B. Expect one notification for A and one for B. Any comparable synthetic bug works.

## Phase 0 thread

Hard-code Planning and Implementation for Phase 0. Discard this script before v0.1. Never extend it into an engine.

Emit a simulated plan and a required question in Planning. Accept a matching reply once and emit the revised plan. The host checks approval separately and starts Implementation. Return a simulated patch inline, entirely in memory. Persist thread events in the local app. Use no external services or agent tools.

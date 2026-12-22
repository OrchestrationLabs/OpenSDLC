# ADR 0004 · Separate workflow intent from provider capabilities

**Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

## Context

Each runtime can expose different tools, events and cancellation semantics. Board definitions should survive a change of runtime.

## Proposal

Store a logical agent profile and required capabilities on the stage. Resolve them before dispatch, pin the selected configuration for the run and translate events inside the adapter. Reject unsupported requirements visibly.

## Alternatives

Embedding provider payloads in cards is quick but ties saved workflows to one API. A universal interface promising every feature would conceal unsupported operations.

## Consequences

Adapters need contract tests and a capability matrix. Preserve provider-specific diagnostics separately and redact them before display.

## How to validate

Run the same definition against a fake and the OpenCode adapter. Compare terminal states and artifacts. Remove a required capability from the fake and verify that dispatch never starts.

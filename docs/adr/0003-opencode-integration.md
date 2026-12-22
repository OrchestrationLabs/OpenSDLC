# ADR 0003 · Evaluate OpenCode as the first agent runtime

**Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

## Context

An agent may accept a task just before the host loses its connection. Blindly starting a replacement can apply edits twice.

## Proposal

Use a restricted OpenCode session per attempt. Persist an operation identifier before dispatch and associate the provider session as soon as it is known. Pause for reconciliation when acceptance is uncertain.

## Alternatives

A CLI subprocess is easy to launch but harder to reconnect to. Direct model calls would make OpenSDLC responsible for tool execution and session management.

## Consequences

Recovery depends on the capabilities of a tested OpenCode version. A timeout alone cannot establish that an edit failed. Budget for a manual recovery path.

## How to validate

Record the [connection scope and authentication evidence](../PROVIDER_ACCESS.md) before enabling a live provider. Interrupt the client after provider acceptance, both before and after storing the session ID. Resume a known session or surface an unresolved attempt. Verify one edit, cancellation behaviour and the collected diff.

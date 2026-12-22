# ADR 0002 · Evaluate Elsa for durable workflows

**Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

## Context

A reviewer can take hours to approve a plan. The API may restart during that interval, and clients may repeat a decision after losing the response.

## Proposal

Map a pinned workflow version to Elsa activities behind an adapter. Persist the wait in PostgreSQL. Record the review against its revision and deduplicate the resume command.

## Alternatives

A custom state machine gives precise control but requires building durable waits and recovery. A separate orchestration service introduces another runtime for local development.

## Consequences

Elsa persistence and version compatibility become upgrade concerns. Keep engine identifiers private to the adapter and correlate each wait to an application run.

## How to validate

Persist a wait, restart, submit the same approval concurrently twice and count implementation starts. Require exactly one. If the engine cannot restore the pinned version, revisit the adapter before committing to Elsa.

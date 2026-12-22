# ADR 0001 · Keep the application modular in one deployment

**Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

## Context

Moving a card can start a run, evaluate a policy and record a decision. Splitting each responsibility into a service would make the first recovery test depend on several network boundaries.

## Proposal

Use one ASP.NET Core host with a background dispatcher. Give each module its own contracts and PostgreSQL schema. Run agent processes outside the application trust boundary.

## Alternatives

Independent services allow separate scaling but add delivery and deployment concerns. A single shared data model is simpler initially but lets modules silently bypass policy.

## Consequences

The host is a shared failure domain. Keep durable work in storage and measure queue delays before extracting a worker.

## How to validate

Trace one card from the board to execution. Check module dependencies and database access for cross-module writes. Restart the host during review and recover the same run.

# Classify risk and route reviews

**Proposed · v0.1, deeper analysis in v0.2** · [Design](design.md) · [Scenarios](specs/risk-classification/spec.md) · [Tasks](tasks.md)

## Why

A reviewer needs to know why a stage stopped and who can release it. Later features start work and deployments by risk, so a dangerous one-line change must never look small.

## What Changes

Evaluate planned and actual changes in Governance using deterministic rules. Nine questions rate how much damage a change could do and how likely a mistake is. A table combines both, and the level is never below the damage. Record the evidence and route requests to the local review inbox.

## Capabilities

### New Capabilities

- `risk-classification` — Classify risk and route reviews.

## Impact

[Architecture](../../../docs/ARCHITECTURE.md) · [Roadmap](../../../docs/ROADMAP.md)

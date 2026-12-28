# offline-agent Specification

## Purpose

Let developers exercise the agent contract without a provider account. The Phase 0 demo uses it.

## Requirements

### Requirement: Offline assignment

The fake agent SHALL run without credentials or network access and identify all results as simulated.

#### Scenario: Repeatable success

- **WHEN** a developer completes the same synthetic assignment twice with identical answers and explicit approvals with network access disabled
- **THEN** both runs return the same ordered event types and patch content, correlated to their operation IDs, without editing the checkout

#### Scenario: Cancellation

- **WHEN** the developer cancels before completion
- **THEN** the fake records cancellation and emits neither success nor a completed patch

### Requirement: Answer a simulated question

The fake SHALL wait for a matching answer before revising its plan.

#### Scenario: Reply

- **WHEN** the operator answers a required question twice
- **THEN** one revised plan appears with no patch until the host separately authorizes Implementation

#### Scenario: Wrong attempt

- **WHEN** a reply references a previous attempt
- **THEN** the pending question stays open and the fake does not advance

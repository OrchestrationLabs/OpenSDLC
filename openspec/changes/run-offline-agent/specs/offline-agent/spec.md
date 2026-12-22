## ADDED Requirements

### Requirement: Offline assignment

The fake agent SHALL run without credentials or network access and identify all results as simulated.

#### Scenario: Repeatable success

- **WHEN** a developer runs the same synthetic assignment twice with network access disabled
- **THEN** both runs return the same ordered event types and patch content, correlated to their operation IDs, without editing the checkout

#### Scenario: Cancellation

- **WHEN** the developer cancels before completion
- **THEN** the fake records cancellation and emits neither success nor a completed patch

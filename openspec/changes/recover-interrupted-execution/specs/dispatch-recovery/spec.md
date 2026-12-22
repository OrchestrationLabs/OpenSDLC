## ADDED Requirements

### Requirement: Reconcile before retry

The host SHALL check the original attempt before issuing another edit.

#### Scenario: Known session

- **WHEN** the host restarts after saving the session ID
- **THEN** it inspects or rejoins the session without a second edit

#### Scenario: Ambiguous acceptance

- **WHEN** the host stops after acceptance before saving the session ID and cannot identify the session
- **THEN** the run pauses for manual inspection without dispatching a replacement or reporting a fix

#### Scenario: Repeated completion

- **WHEN** the same completion arrives twice after recovery
- **THEN** only one result advances the run and the remaining limits do not reset

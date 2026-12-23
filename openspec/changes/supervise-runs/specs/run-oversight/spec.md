## ADDED Requirements

### Requirement: Observe stalled runs and propose a pause

The deterministic v0.2 watchdog SHALL use no model and SHALL observe only authorized events and propose only policy-checked commands.

#### Scenario: Stalled run

- **WHEN** a run exceeds its configured inactivity threshold
- **THEN** one pause proposal cites the evidence and only the host can apply it after authorization

#### Scenario: Repeated event

- **WHEN** the same event arrives twice or progress resumes before evaluation
- **THEN** no duplicate or stale pause takes effect

#### Scenario: Excess authority

- **WHEN** the Supervisor proposes approval, risk reduction, a budget increase, route change or worker assignment
- **THEN** the host rejects it without side effects and records the reason

#### Scenario: Revoked board access

- **WHEN** the observer loses project access
- **THEN** event delivery and tool reads stop and pending proposals cannot execute

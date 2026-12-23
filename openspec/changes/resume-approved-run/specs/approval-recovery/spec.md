## ADDED Requirements

### Requirement: Restore the pending review

The system SHALL restore the pending review with its saved workflow version and evidence after a restart.

#### Scenario: The board changed during the wait

- **GIVEN** a card paused on plan A under workflow v2
- **WHEN** a developer publishes v3 and restarts the host
- **THEN** the same review shows plan A on v2 and no assignment starts

### Requirement: Consume a matching approval once

The system SHALL resume the saved workflow exactly once for an authorized approval matching the pending action and current evidence.

#### Scenario: Two approvals arrive together

- **GIVEN** the restored review is pending and policy permits the action
- **WHEN** two matching approvals arrive concurrently and one is replayed after restart
- **THEN** the run continues once and the fake agent records one assignment

#### Scenario: The evidence changed

- **GIVEN** plan B has replaced plan A
- **WHEN** a reviewer submits the approval for A
- **THEN** B stays pending, the reviewer sees why and no assignment starts

#### Scenario: Permission was revoked

- **GIVEN** the reviewer lost approval rights while the host was offline
- **WHEN** the reviewer approves the saved plan after restart
- **THEN** the system denies the request and leaves the review pending

### Requirement: Independent recovery

Execution SHALL reconstruct run state without reading adapter storage.

#### Scenario: Upgrade and republish

- **WHEN** the package version changes while a v2 wait is pending and v3 is published
- **THEN** the original wait remains visible from PostgreSQL alone and resumes v2

#### Scenario: Atomic decision

- **WHEN** two valid approvals race after restart
- **THEN** one transaction consumes the wait and stores one decision and one resume command or none on rollback

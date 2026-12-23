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

### Requirement: Execute the published route

The engine SHALL execute runtime-defined routes and retain the pinned version through recovery.

#### Scenario: Publish without rebuilding

- **WHEN** an operator connects new stages and publishes v3
- **THEN** new runs follow v3 while active runs retain v2

#### Scenario: Recover both waits

- **WHEN** a restart and package upgrade occur at a question or approval
- **THEN** the same wait resumes once with matching input and no other gate is skipped

#### Scenario: Cancel a run

- **WHEN** a reply or completion arrives after cancellation
- **THEN** no stage starts and the board shows Cancelled

#### Scenario: Replay progress

- **WHEN** the board rebuilds from duplicate engine events
- **THEN** the final stage and status match engine history without a second dispatch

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

The run saga SHALL execute runtime-defined routes and retain the pinned version through recovery.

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

- **WHEN** the board rebuilds from duplicate run events
- **THEN** the final stage and status match the run's events without a second dispatch

### Requirement: Survive runtime failures

The run saga SHALL complete each step once, bound every wait and pause work it cannot finish.

#### Scenario: Killed mid-step

- **WHEN** the host is killed while a handler runs and then restarts
- **THEN** the step completes once and no second assignment starts

#### Scenario: Silent agent

- **WHEN** an assigned agent never replies before the wait's timeout
- **THEN** the run shows Paused with the reason and no later stage starts

#### Scenario: Message always fails

- **WHEN** a message fails every configured retry
- **THEN** it is kept for replay and the run shows Paused with the reason

#### Scenario: Simultaneous completions

- **WHEN** two fake assignments in one stage complete at the same moment
- **THEN** both results are recorded and the stage advances once

#### Scenario: Stale attempt

- **WHEN** a reply or timeout carries an attempt ID that is no longer current
- **THEN** the saga ignores it and records why

#### Scenario: Stale assignment

- **WHEN** an assignment is delivered after its attempt or its run has ended
- **THEN** no agent starts

#### Scenario: Timeout across a restart

- **WHEN** the host restarts while a timeout is pending
- **THEN** the timeout fires once at its due time

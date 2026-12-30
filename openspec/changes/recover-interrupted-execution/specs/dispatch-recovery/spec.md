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

### Requirement: Durable command delivery

The host SHALL persist accepted state and pending work atomically and reject stale worker updates.

#### Scenario: Transaction fails

- **WHEN** committing the state change fails
- **THEN** no command is available to dispatch and no partial change is visible

#### Scenario: Restart before dispatch

- **WHEN** the process stops after commit but before the worker sends the command
- **THEN** the pending command survives restart with the original operation key

#### Scenario: Concurrent handlers

- **WHEN** two handlers process the same operation and one carries a stale attempt ID
- **THEN** only the current attempt can record completion and uncertain external work is inspected before another attempt

#### Scenario: Simultaneous duplicates

- **WHEN** the same assignment is delivered several times at the same moment
- **THEN** one delivery looks up and creates the session while the others wait, and one session exists

### Requirement: Detect stuck runs

The host SHALL pause an unfinished run that has no message in flight, no scheduled timeout and no open human wait.

#### Scenario: Nothing pending

- **WHEN** the scheduled check finds an unfinished run with none of the three
- **THEN** the run shows Paused with the reason and no stage starts

#### Scenario: Waiting for a person

- **WHEN** the scheduled check finds a run waiting for an approval, an answer, a Manual result or Resume
- **THEN** the run is left unchanged

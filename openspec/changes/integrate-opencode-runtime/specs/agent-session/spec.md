## ADDED Requirements

### Requirement: Bounded dispatch

The adapter SHALL enforce permissions and limits throughout a session.

#### Scenario: Access denied

- **WHEN** a required tool is denied or authorization has expired or been revoked
- **THEN** dispatch is blocked and the missing permission is visible

#### Scenario: Limits reached

- **WHEN** quota, retry allowance or an enforced budget is exhausted
- **THEN** work pauses without another attempt or paid fallback

#### Scenario: Endless requests

- **WHEN** the provider ends every reply early, the runtime keeps asking and the adapter is not running
- **THEN** the gateway refuses the next request at the limit and the run pauses with the reason

#### Scenario: Agent approves itself

- **WHEN** an agent uses the runtime's own password to approve its request
- **THEN** the sandbox and the gateway still block what the assignment does not allow, and no other assignment is reachable

#### Scenario: Unknown cost

- **WHEN** a provider omits spend
- **THEN** cost stays unknown and work requiring an unverifiable hard cap is blocked

#### Scenario: Sensitive output

- **WHEN** a fake emits a dummy credential
- **THEN** logs and streams redact it and unsafe artifacts cannot be published

### Requirement: Session results

The adapter SHALL preserve the outcome across reconnects.

#### Scenario: Success

- **WHEN** an authorized assignment completes
- **THEN** the caller receives ordered progress and a patch tied to the base commit

#### Scenario: Interrupted work

- **WHEN** the runtime crashed during the work and the same start arrives again
- **THEN** the adapter inspects the session and the run pauses, without a second execution

#### Scenario: Simultaneous starts

- **WHEN** one operation is started several times at the same moment
- **THEN** one session exists

#### Scenario: Stopping

- **WHEN** a run is cancelled while a detached process of the agent still runs
- **THEN** the run shows Stopping and no replacement starts until the sandbox and its processes are verified gone

#### Scenario: Cancellation

- **WHEN** the client reconnects after cancellation and a late success arrives
- **THEN** the run remains cancelled and schedules no further work

### Requirement: Inbound conversation capabilities

The adapter SHALL advertise only verified capabilities for the pinned version and preserve message identity.

#### Scenario: Stream and question

- **WHEN** a session streams output and a blocking question
- **THEN** ordered events reach the card's conversation and a verified reply returns to that session and attempt once

#### Scenario: Questions unsupported

- **WHEN** the runtime lacks a required question channel
- **THEN** dispatch is blocked with the missing capability before an edit starts

#### Scenario: Mid-session input supported

- **WHEN** the runtime acknowledges an instruction while running
- **THEN** only the targeted attempt shows delivered

#### Scenario: Mid-session input unavailable

- **WHEN** the runtime cannot accept a live instruction
- **THEN** the UI shows queued until the next safe point in that attempt or offers revision if the attempt ends

#### Scenario: Abort

- **WHEN** an abort request races with completion
- **THEN** the adapter distinguishes an acknowledged stop from an unknown outcome and reconciles before any retry

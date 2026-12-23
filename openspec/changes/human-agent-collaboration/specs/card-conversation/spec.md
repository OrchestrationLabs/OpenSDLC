## ADDED Requirements

### Requirement: Card history

OpenSDLC SHALL preserve authorized conversation history with the stage and attempt that produced each message.

#### Scenario: Stage filter

- **WHEN** a user filters the card by Planning after moving it to Testing and refreshing
- **THEN** the original plan discussion and revisions remain visible without mixing in test messages

#### Scenario: No implicit routing

- **WHEN** the displayed column differs from the active stage
- **THEN** the composer shows the actual recipient and does not send to the displayed column automatically

#### Scenario: Chat versus approval

- **WHEN** a user writes “approved” in chat
- **THEN** the message is recorded but the review remains pending until an authorized decision

### Requirement: Clarification

A required question SHALL wait for a matching authorized answer and survive restart.

#### Scenario: Answer after restart

- **WHEN** a reviewer answers the restored question twice
- **THEN** one answer is accepted and only the original wait is released once

#### Scenario: Stale or unauthorized response

- **WHEN** an answer targets a replaced attempt, cancelled run or inaccessible card
- **THEN** the request is rejected without disclosure or dispatch

#### Scenario: Separate gates

- **WHEN** the reviewer answers while a manual pause or approval is outstanding
- **THEN** the reply is saved and the other gate still blocks work

### Requirement: Execution controls

The card SHALL report delivery and execution state accurately across runtime capabilities.

#### Scenario: Live instructions

- **WHEN** a supported agent acknowledges the instruction for this attempt
- **THEN** the message shows delivered and remains in history

#### Scenario: Queued instructions

- **WHEN** the runtime cannot accept input immediately
- **THEN** the card shows queued until a safe point and never silently transfers input to a new attempt

#### Scenario: Pause requested

- **WHEN** an agent cannot stop immediately
- **THEN** new scheduling stops and the UI shows pausing until a safe boundary is confirmed

#### Scenario: Cancel or retry

- **WHEN** a user cancels with a pending question and a delayed response arrives
- **THEN** the question stays closed and no new attempt starts without a separately authorized safe action

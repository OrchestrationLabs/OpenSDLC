## ADDED Requirements

### Requirement: Card history

OpenSDLC SHALL preserve authorized conversation history with the stage and attempt that produced each message.

#### Scenario: Thread first

- **WHEN** the operator opens a running card
- **THEN** its current stage thread shows output, questions and inline artifacts in sequence, with review buttons outside chat

#### Scenario: Read older work

- **WHEN** the operator selects an earlier stage and filters for diffs
- **THEN** the view shows matching references from that thread without moving the card or redirecting messages

#### Scenario: Reconnect

- **WHEN** the SSE connection drops after event 7 and event 8 is delivered twice on replay
- **THEN** the client displays event 8 once, retrieves any gaps and never repeats a command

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

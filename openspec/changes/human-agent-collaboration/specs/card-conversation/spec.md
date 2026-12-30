## ADDED Requirements

### Requirement: Card history

OpenSDLC SHALL keep one conversation per card and SHALL show the stage and attempt that produced each message.

#### Scenario: One conversation

- **WHEN** the operator opens a card in Testing
- **THEN** Planning, Implementation and Testing appear in one timeline in order, each under its own heading, with review buttons outside the chat

#### Scenario: Stage runs again

- **WHEN** Planning runs a second time after Testing
- **THEN** a new Planning part appears at the end and the first one is unchanged

#### Scenario: Question while reading older work

- **WHEN** an agent asks a question while the operator reads an earlier stage
- **THEN** the question appears above the text field and the reading position does not move

#### Scenario: Read older work

- **WHEN** the operator selects an earlier stage and filters for diffs
- **THEN** the view shows the matching entries without moving the card or changing who receives a message

#### Scenario: Recipient ends

- **GIVEN** the operator typed a message to the Planning agent and has not sent it
- **WHEN** the card moves to Implementation
- **THEN** the text stays and is sent to the coding agent only after the operator confirms the new recipient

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

### Requirement: Stream safe updates

The UI SHALL use independent board and selected-run sequences and show content-free working events while buffering agent text. The UI SHALL receive agent text only as screened whole messages.

#### Scenario: Many cards

- **WHEN** the board shows 100 runs and one card opens
- **THEN** one board stream and one detail stream reconnect independently without missing or repeating updates

#### Scenario: Split secret

- **WHEN** two chunks contain parts of one credential
- **THEN** neither chunk reaches logs, storage or SSE and the assembled message is redacted before release

#### Scenario: Incomplete output

- **WHEN** the stream ends mid-message or exceeds its size limit
- **THEN** discard raw content and deliver only a safe placeholder

#### Scenario: Working while a message is buffered

- **WHEN** an agent is still writing a long response
- **THEN** the conversation shows a working indicator from a fixed activity code without exposing any partial text
- **AND** the indicator clears when the screened response arrives or the attempt stops

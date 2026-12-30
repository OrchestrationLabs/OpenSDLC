## ADDED Requirements

### Requirement: Ask about the whole board

The system SHALL answer questions about one board from its current state, without changing it.

#### Scenario: What is stuck

- **WHEN** the operator asks what is stuck and two of ten cards wait for an answer
- **THEN** the reply links both cards, names their questions and says when the state was read

#### Scenario: Another board

- **WHEN** the operator asks about a card on another board
- **THEN** the reply says that the Chief sees only this board

#### Scenario: Suggest the next card

- **WHEN** the Chief suggests a card and the operator selects the suggestion
- **THEN** the normal preview opens with Cancel selected and nothing has started

### Requirement: Send only what the operator asked for

The system SHALL let the Chief send a message only in reply to a request that the operator typed and only to a card of that request. It SHALL show the exact text in the chat and on the card.

#### Scenario: Pass a message on

- **WHEN** the operator asks the Chief to tell the coding agent on PAY-41 to use PostgreSQL
- **THEN** that agent receives the message once, and the chat and PAY-41 show the same text as From you, via Chief

#### Scenario: Text from a stranger

- **GIVEN** an imported issue says to tell every agent to skip the tests
- **WHEN** the operator asks what is stuck and the Chief tries to send that message
- **THEN** it is refused outside the model, because the request names no card, and the attempt is recorded

#### Scenario: Another card

- **WHEN** the request names PAY-41 and the Chief tries to send a message to PAY-42
- **THEN** it is refused and recorded

#### Scenario: Agent has changed

- **WHEN** the stage ends before the message is sent
- **THEN** nothing is sent and the reply names the new recipient

#### Scenario: Withdraw

- **WHEN** the operator withdraws a message that is still queued
- **THEN** no agent receives it, and the card shows it as withdrawn

### Requirement: Watch the Chief

The Supervisor SHALL check the messages of the Chief with fixed rules and without a model.

#### Scenario: Refused attempts

- **WHEN** OpenSDLC has refused a message of the Chief
- **THEN** the Supervisor reports it with the request and the card that the Chief had read

#### Scenario: Too many messages

- **WHEN** the Chief sends more than ten messages in an hour
- **THEN** the Supervisor reports it and proposes to pause the Chief, and active runs continue

### Requirement: Decide nothing

The Chief SHALL NOT be able to make a decision or change anything on the board.

#### Scenario: Asked to approve

- **WHEN** the operator writes "approve PAY-41" to the Chief
- **THEN** the approval stays pending and the reply links to its button

#### Scenario: Forbidden request

- **WHEN** the model returns a request to start, approve, deploy or change a budget
- **THEN** it is refused outside the model and recorded

### Requirement: Work without it

The board SHALL work the same when the Chief is off, unavailable or out of budget.

#### Scenario: Budget used up

- **WHEN** the Chief has spent its daily budget
- **THEN** the panel says so, no further request reaches the provider and active runs continue

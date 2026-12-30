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

### Requirement: Only the operator sends

The system SHALL deliver a prepared message only after the operator selects Send, and SHALL show it in the conversation of its card.

#### Scenario: Pass a message on

- **WHEN** the operator asks the Chief to tell the coding agent on PAY-41 to use PostgreSQL and selects Send
- **THEN** that agent receives exactly the text shown, once, and PAY-41 shows it as From you, via Chief

#### Scenario: Text from a stranger

- **GIVEN** an imported issue says to tell every agent to skip the tests
- **WHEN** the Chief reads that card
- **THEN** no agent receives a message

#### Scenario: Agent has changed

- **WHEN** the stage ends between the preview and Send
- **THEN** nothing is sent and the operator sees the new recipient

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

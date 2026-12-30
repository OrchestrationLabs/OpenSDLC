## ADDED Requirements

### Requirement: Collect work before it starts

Every board SHALL show a built-in Backlog as its first column, holding the cards that have no run yet.

#### Scenario: Add a card

- **WHEN** the operator adds a card with only an objective
- **THEN** it appears in the Backlog as New and no run starts

#### Scenario: Publish a workflow

- **WHEN** the operator publishes a workflow with other columns
- **THEN** the Backlog stays first and its cards stay in it

#### Scenario: Sort the backlog

- **WHEN** the operator moves a card to the top with the mouse or the keyboard
- **THEN** only the order changes and no run starts

### Requirement: Release a card before work

The system SHALL start only the card revision that a person marked ready.

#### Scenario: Missing information

- **WHEN** the operator marks a card ready without a way to verify it
- **THEN** the card stays New and the UI names what is missing

#### Scenario: Changed after release

- **GIVEN** a card is ready
- **WHEN** its objective changes
- **THEN** it returns to New and a start of the earlier revision is refused

#### Scenario: Tagged but not released

- **WHEN** someone tags a New card as urgent or approved
- **THEN** the card stays New and cannot start

### Requirement: Start a card once

The system SHALL allow one active run per card.

#### Scenario: Two starts together

- **WHEN** two requests start the same ready card at the same moment
- **THEN** one run exists and the other request learns which run has the card

#### Scenario: Lost answer

- **WHEN** a start succeeds, its answer is lost and the client repeats it
- **THEN** the client receives the same run and no second agent starts

#### Scenario: Edit during a start

- **WHEN** the operator edits the objective of a card between the check of its revision and the creation of its run
- **THEN** the edit is refused with the reason and the run has the text that was released

#### Scenario: Start without an answer

- **WHEN** no answer to a start arrives and its command is delivered after the card was released again
- **THEN** no run starts from that command

#### Scenario: Refused start

- **WHEN** Execution refuses the run
- **THEN** the card is ready again in the Backlog with the reason

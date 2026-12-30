## ADDED Requirements

### Requirement: Start safe

The system SHALL keep every automatic start, spend and outside write off until the operator turns it on.

#### Scenario: New project

- **WHEN** the operator creates a project and a board
- **THEN** pulling, import, triage and deployment are off

#### Scenario: Confirm more automation

- **WHEN** the operator turns pulling on while two cards are ready
- **THEN** a preview names the card that would start, with Cancel selected, and nothing starts before confirmation

### Requirement: Keep limits in order

A narrower scope SHALL only make a limit stricter.

#### Scenario: Looser board

- **GIVEN** the project allows two active runs per board
- **WHEN** the operator sets three on one board
- **THEN** the change is refused with the project's limit

#### Scenario: Stricter during a run

- **WHEN** the operator changes a column to Always review while a run is active
- **THEN** that run waits for approval at the column's exit

#### Scenario: Looser during a run

- **WHEN** the operator changes a column to Automatic while a run is active
- **THEN** that run keeps its review and only new runs skip it

### Requirement: Protect the safety rules

No setting SHALL bypass a denied path, a failed check, a required approval or the sandbox.

#### Scenario: Everything automatic

- **GIVEN** every setting is at its most automatic choice
- **WHEN** a run changes a denied path or a required check fails
- **THEN** the run stops as before

#### Scenario: Changed by an agent

- **WHEN** an agent, an issue or a message asks for a different setting
- **THEN** nothing changes

#### Scenario: Look up a change

- **WHEN** the operator opens a setting
- **THEN** its value, its source and its last change with time and operator are shown

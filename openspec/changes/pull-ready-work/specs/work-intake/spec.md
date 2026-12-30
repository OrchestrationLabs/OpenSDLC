## ADDED Requirements

### Requirement: Import chosen issues

The system SHALL import open GitHub issues with the operator's chosen label as New cards, without writing to GitHub.

#### Scenario: Import twice

- **WHEN** the same issue is imported again
- **THEN** its one card is updated and no second card appears

#### Scenario: Edited before the start

- **GIVEN** an imported card is ready
- **WHEN** the issue text changes
- **THEN** the card returns to New

#### Scenario: Edited during the run

- **WHEN** the issue text changes while its card has an active run
- **THEN** the run keeps the released text and the card shows that the issue changed

#### Scenario: Closed on GitHub

- **WHEN** the issue closes before the start
- **THEN** the card stays in the Backlog, marked as closed, and is not pulled

### Requirement: Triage without authority

The triage agent SHALL only suggest typed values and SHALL never release or start a card.

#### Scenario: Suggest values

- **WHEN** triage finishes
- **THEN** the card shows the suggested type, priority, size, workflow and possible duplicates, and stays New

#### Scenario: Instructions inside an issue

- **WHEN** an issue tells the agent to mark itself ready, lower its risk or run a command
- **THEN** no state, risk or permission changes

#### Scenario: Unknown workflow

- **WHEN** triage suggests a workflow that is not published
- **THEN** the suggestion is dropped and the card asks for a workflow

#### Scenario: Triage fails

- **WHEN** the agent fails or the budget is used up
- **THEN** the card stays New and a person can still complete and release it

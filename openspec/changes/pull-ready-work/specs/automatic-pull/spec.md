## ADDED Requirements

### Requirement: Pull ready cards within limits

The system SHALL start ready cards automatically only while the board has pulling turned on, a free slot and enough budget.

#### Scenario: A slot becomes free

- **GIVEN** pulling is on, the limit is one and two cards are ready
- **WHEN** the active run ends
- **THEN** the card with the higher priority starts and the other stays ready

#### Scenario: Off by default

- **WHEN** a card becomes ready on a new board
- **THEN** no run starts until a person starts it or turns pulling on

#### Scenario: Not released

- **WHEN** the only cards left are New
- **THEN** nothing starts

#### Scenario: Waiting for review

- **GIVEN** the limit is one and the active run waits for approval
- **WHEN** another card becomes ready
- **THEN** it stays in the Backlog and the board shows that the limit is reached

#### Scenario: A person starts the same card

- **WHEN** the operator starts a card at the moment the board pulls it
- **THEN** one run exists

#### Scenario: Two triggers together

- **GIVEN** one slot is free, the budget covers one run and two cards are ready
- **WHEN** two triggers look for work at the same moment
- **THEN** one card starts and the limit and the budget are not exceeded

#### Scenario: Start refused after the reservation

- **WHEN** Execution refuses the run of a pulled card
- **THEN** the slot and the reserved money are free again and the card shows the reason

#### Scenario: Restart with an open reservation

- **WHEN** the host stops between a reservation and the answer to its start
- **THEN** after the restart the reservation belongs to the one run that exists, or is given back when none does

### Requirement: Stop before harm grows

The system SHALL stop pulling when the budget or repeated failures say so, and SHALL leave the restart to a person.

#### Scenario: Budget reached

- **WHEN** the rest of the daily budget cannot cover the next run
- **THEN** no run starts and the board shows why

#### Scenario: Unknown spending

- **WHEN** the runtime cannot report what a run costs
- **THEN** pulling stops and the board shows why

#### Scenario: Repeated failures

- **WHEN** the set number of runs in a row fail
- **THEN** pulling turns off with the reason and stays off after a restart of the host

#### Scenario: Turned off during work

- **WHEN** the operator turns pulling off while a run is active
- **THEN** no new run starts and the active run continues

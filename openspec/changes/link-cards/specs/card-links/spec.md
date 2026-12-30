## ADDED Requirements

### Requirement: Start work in the right order

The system SHALL NOT pull a card before the changes it waits for are in its starting commit.

#### Scenario: Earlier card still runs

- **GIVEN** pulling is on, and a ready urgent card waits for a card that is running
- **WHEN** a slot becomes free
- **THEN** the next ready card that waits for nothing starts, and the urgent card shows what it waits for

#### Scenario: Completed but not merged

- **GIVEN** the earlier card is Completed and its pull request is still open
- **WHEN** a slot becomes free
- **THEN** the waiting card does not start

#### Scenario: Merged

- **WHEN** the merged commit of the earlier card is part of the starting commit
- **THEN** the waiting card can start, and its run uses that starting commit

#### Scenario: Earlier card failed

- **WHEN** the earlier card ends as Failed, Rejected or Cancelled
- **THEN** the waiting card stays and the board asks what to do

#### Scenario: Circle

- **WHEN** two requests link two cards to each other at the same moment
- **THEN** one link is stored, and the other is refused with the names of both cards

#### Scenario: Start anyway

- **WHEN** the operator starts a waiting card
- **THEN** a preview names the missing changes with Cancel selected, and nothing starts before confirmation

### Requirement: Group cards under a goal

The system SHALL show the progress of a goal from its cards and SHALL never run the goal itself.

#### Scenario: Progress

- **WHEN** two of five cards are Completed and one is Cancelled
- **THEN** the goal shows 2 of 5 done and names the cancelled card

#### Scenario: Suggested split

- **WHEN** the triage agent proposes five cards for a goal
- **THEN** none exists until the operator accepts it, and each accepted card is New

#### Scenario: Start a goal

- **WHEN** a client asks to release or start a goal
- **THEN** the request is refused with the reason

### Requirement: Show overlapping changes

The system SHALL show when active or unmerged work will change the same files in one repository.

#### Scenario: Warn

- **GIVEN** the setting is Warn
- **WHEN** two approved plans name the same file
- **THEN** both cards show the other card and the file, and both continue

#### Scenario: Wait

- **GIVEN** the setting is Wait
- **WHEN** a second plan that names the same file is approved
- **THEN** the second run pauses before its first edit and the first continues

#### Scenario: Starting commit moved

- **WHEN** the first change is merged and the paused run continues
- **THEN** a revised plan on the new commit needs its own approval

### Requirement: Show where a card came from

The system SHALL record who created a card and which card led to it, and SHALL NOT let this record change the order of work.

#### Scenario: New card from a message

- **WHEN** the operator creates a card from a message on PAY-41
- **THEN** the new card is New and shows Created from PAY-41, and PAY-41 shows it under Led to

#### Scenario: Accepted suggestion

- **WHEN** the operator accepts a card that an agent suggested
- **THEN** the card names the agent and its run as the creator and the operator as the person who accepted it

#### Scenario: Problem outside the plan

- **WHEN** a coding agent reports a bug outside its approved plan
- **THEN** the inbox shows the suggestion with its source run, and no card exists before the operator accepts it

#### Scenario: Still running

- **WHEN** a ready card was created from a card that is still running
- **THEN** it can start, because Created from is not Waits for

### Requirement: Only a person links cards

Agents and imported text SHALL only suggest links.

#### Scenario: Imported text

- **WHEN** an imported issue says that it blocks another issue
- **THEN** a suggestion appears and the order of work does not change

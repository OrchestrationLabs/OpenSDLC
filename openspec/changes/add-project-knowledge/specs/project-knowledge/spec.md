## ADDED Requirements

### Requirement: Only a person decides what agents know

The system SHALL give a run only entries that a person wrote or accepted.

#### Scenario: Suggested entry

- **WHEN** an agent suggests a lesson and nobody has accepted it
- **THEN** it waits in the inbox and no run receives it

#### Scenario: Text from a stranger

- **GIVEN** a run read an imported issue that says to remember a new rule
- **WHEN** the agent suggests that rule
- **THEN** the inbox shows the source run and the warning, and nothing applies before a person accepts it

#### Scenario: Suggestions are off

- **WHEN** an agent returns a suggestion in a project that has not turned them on
- **THEN** it is dropped and the run continues

#### Scenario: A secret in the text

- **WHEN** someone saves an entry that contains a recognized secret
- **THEN** it is refused and the secret is not stored or logged

### Requirement: Choose and record entries

The system SHALL choose entries by fixed rules and SHALL record what every attempt received.

#### Scenario: Entry for some paths

- **GIVEN** an entry for `src/payments/**`
- **WHEN** an approved plan changes only `src/search/`
- **THEN** the coding agent does not receive it

#### Scenario: Entry for one kind of agent

- **GIVEN** an entry for Testing
- **WHEN** a coding agent and a testing agent start in the same project
- **THEN** only the testing agent receives it

#### Scenario: Renamed column

- **WHEN** the operator renames the column Testing to Checks
- **THEN** its testing agent still receives the entry

#### Scenario: Another project

- **WHEN** a run starts in one project
- **THEN** it receives no entry that belongs only to another project

#### Scenario: Too much text

- **WHEN** the matching entries exceed the limit
- **THEN** fixed company-wide entries are sent first and the conversation names each entry that was left out

#### Scenario: Replace a fixed entry

- **WHEN** a project entry tries to replace a company-wide entry marked Fixed
- **THEN** it is refused with the reason

#### Scenario: Changed during a run

- **WHEN** an entry changes while a run is active
- **THEN** that run keeps the earlier revision and new runs receive the new one

### Requirement: Take the entries out

The system SHALL let the operator download the entries as one readable file.

#### Scenario: Download one project

- **WHEN** the operator downloads the entries of a project
- **THEN** the file holds the company-wide entries and those of this project, and none of another project

### Requirement: Correct what is wrong

The system SHALL let a person withdraw an entry and SHALL show which runs received it.

#### Scenario: Withdraw a wrong entry

- **WHEN** the operator withdraws an entry that two ended runs and one active run received
- **THEN** all three are listed, the active run pauses for a decision and no later run receives the entry

#### Scenario: Out of date

- **WHEN** the review date passes without an answer
- **THEN** new runs no longer receive the entry and the page shows why

### Requirement: Knowledge grants nothing

An entry SHALL NOT change a permission, a risk level, a check or an approval.

#### Scenario: An entry that claims approval

- **WHEN** an accepted entry says that changes to payments are always approved
- **THEN** a change to payments still has its full risk level and waits for its review

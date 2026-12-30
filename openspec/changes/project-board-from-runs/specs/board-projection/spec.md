## ADDED Requirements

### Requirement: One authoritative stage

The board SHALL show one column and one status derived from the run, with identical drag and keyboard behaviour.

#### Scenario: Inspect history

- **WHEN** the operator selects Planning while Testing is paused
- **THEN** the conversation opens at Planning and the card remains paused in Testing with no writes or cost

#### Scenario: Default cancellation

- **WHEN** the operator drags a running card to a prior stage
- **THEN** the preview defaults to Cancel and no position, approval, budget or dispatch changes

#### Scenario: Stale preview

- **WHEN** the workflow advances before confirmation
- **THEN** the server rejects the stale command and the card shows the committed stage

#### Scenario: Free sorting

- **WHEN** the operator sorts cards with no active run
- **THEN** only list order changes and no stage starts

#### Scenario: Unsafe target

- **WHEN** the target skips a gate or conflicts with an active edit
- **THEN** the UI explains the refusal and the run stays authoritative

### Requirement: Explicit execution

The system SHALL validate the targeted run, stage, revision, permissions and remaining limits before execution.

#### Scenario: Resume

- **WHEN** a paused test has valid prerequisites and the user confirms Resume
- **THEN** the existing attempt continues without starting another assignment

#### Scenario: Rerun

- **WHEN** the user explicitly reruns a completed stage and the request is redelivered
- **THEN** one new attempt is recorded with the original history intact

#### Scenario: Revision

- **WHEN** the reviewer requests a new plan with feedback
- **THEN** the original remains visible and dependent execution waits for the replacement and required approval

#### Scenario: Denied action

- **WHEN** a required input, approval, permission or budget is missing
- **THEN** the action stays blocked and the user sees why

### Requirement: Preserve pinned columns

The board SHALL display one status and one stage per active card across publications.

#### Scenario: Retire a column

- **WHEN** v3 removes or renames Planning during a v2 review
- **THEN** the card remains under Planning marked Retired v2 with Needs approval and only new runs use v3

#### Scenario: Last run ends

- **WHEN** the final v2 run ends
- **THEN** the old column disappears and original stage names remain in history

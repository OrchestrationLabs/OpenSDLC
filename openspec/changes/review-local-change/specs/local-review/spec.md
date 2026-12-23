## ADDED Requirements

### Requirement: Board commands

The board SHALL preserve the route and versions chosen at run start.

#### Scenario: Repeated move

- **WHEN** the same card movement is submitted twice
- **THEN** the position changes once without starting, rewinding or resuming a run

#### Scenario: Workflow edited

- **WHEN** a developer publishes a new route or agent profile and refreshes
- **THEN** the existing run keeps its versions and the next run uses the new publication

#### Scenario: Invalid move

- **WHEN** a keyboard or drag move violates board permissions or would disrupt active execution
- **THEN** the card returns to its previous position with the reason

### Requirement: Review policy

The system SHALL enforce project policy before consequential actions.

#### Scenario: Competing rules

- **WHEN** a column permits an action that project policy forbids
- **THEN** the first applicable project restriction wins and neither routing nor model confidence can bypass it

#### Scenario: Failed or uncertain work

- **WHEN** required checks fail or execution is uncertain
- **THEN** the card pauses for inspection before any optional automatic step

#### Scenario: Revision limit

- **WHEN** the reviewer requests more changes than the revision budget permits
- **THEN** the run pauses with its history intact

#### Scenario: Routine work

- **WHEN** low-risk documentation passes required checks at a conditional step
- **THEN** the step proceeds under default policy without an optional prompt

#### Scenario: Escalation

- **WHEN** risk evidence is missing or a protected file is newly touched
- **THEN** the run pauses before proceeding and explains the reason

#### Scenario: Duplicate decision

- **WHEN** a reviewer submits a resolved request again
- **THEN** the UI displays the recorded outcome without starting another assignment

#### Scenario: Superseded diff

- **WHEN** a reviewer approves an older diff
- **THEN** the decision is rejected and the current diff is shown

#### Scenario: Manual or required review

- **WHEN** a manual step or mandatory plan review is reached
- **THEN** the run waits for the required input or explicit approval

#### Scenario: Cancelled review

- **WHEN** a pending review is cancelled and the page reloads
- **THEN** the request stays closed and no work starts

### Requirement: Local handoff

The system SHALL present evidence before any developer applies a patch.

#### Scenario: Reviewed fix

- **WHEN** the developer requests a revision, restarts while waiting and approves the new plan
- **THEN** the timeline shows the revised plan, local diff and independent test results without changing the original checkout or publishing

#### Scenario: Failed checks

- **WHEN** a replay check fails
- **THEN** the patch and failure log remain available and retries stop at the configured limit

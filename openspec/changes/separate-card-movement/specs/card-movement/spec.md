## ADDED Requirements

### Requirement: Position and execution

The board SHALL handle movement separately from execution for keyboard and drag actions.

#### Scenario: Round trip

- **WHEN** a user moves from paused Testing to completed Planning and back without editing inputs
- **THEN** both statuses, attempts, results, approvals and budget remain unchanged, with zero agent calls

#### Scenario: No run yet

- **WHEN** a card with no run moves into Implementation twice using one command ID
- **THEN** one position change is recorded and no run starts

#### Scenario: Unsafe move

- **WHEN** a worker is actively editing or the move conflicts with a newer revision
- **THEN** the server refuses the move, restores the authoritative position and explains why without stopping the worker

#### Scenario: Approval pending

- **WHEN** a permitted move places a waiting card beyond the review column
- **THEN** the pending review stays visible and downstream execution remains blocked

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

### Requirement: Result validity

The system SHALL reuse valid results and invalidate only work dependent on changed inputs.

#### Scenario: Cosmetic edit

- **WHEN** the title changes without being used as input or a user adds an unrelated comment
- **THEN** the same valid results remain available without new work

#### Scenario: New patch

- **WHEN** a revised implementation changes the patch hash
- **THEN** dependent tests, security checks and review become outdated while unrelated work stays valid

#### Scenario: Uncertain evidence

- **WHEN** an input hash is missing or a stale result arrives after a revision
- **THEN** the result cannot satisfy a gate and no automatic rerun starts

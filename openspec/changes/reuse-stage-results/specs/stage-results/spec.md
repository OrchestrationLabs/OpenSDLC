## ADDED Requirements

### Requirement: Reuse valid stage results

The system SHALL reuse only successful results with matching inputs and valid evidence.

#### Scenario: Changed instruction

- **WHEN** a new effective instruction changes a consumed input
- **THEN** the affected stage and downstream consumers become stale without invalidating independent outputs

#### Scenario: Explicit rerun

- **WHEN** an authorized user reruns a stage with identical inputs
- **THEN** one fresh attempt starts without silently reusing the old result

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

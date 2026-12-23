## ADDED Requirements

### Requirement: Define checks and artifacts

The runner SHALL bind required results to the pinned check, base and exact patch.

#### Scenario: Pass

- **WHEN** the approved command exits as expected within its deadline
- **THEN** the report references the tested diff and check version

#### Scenario: Timeout or failure

- **WHEN** a required check times out or returns an unexpected code
- **THEN** the runner stops remaining children, saves a nonpassing report and blocks advancement

#### Scenario: Changed evidence

- **WHEN** a path estimate is missing, a hash differs or a check version changes
- **THEN** the stage cannot reuse the evidence or advance until valid evidence replaces it

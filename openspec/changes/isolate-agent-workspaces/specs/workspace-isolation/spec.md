## ADDED Requirements

### Requirement: Isolated execution

The runner SHALL enforce the same restrictions on agents and test children.

#### Scenario: Restricted files

- **WHEN** both processes try to read an outside marker or host credentials
- **THEN** access fails and original files, including uncommitted edits, stay unchanged

#### Scenario: Missing isolation

- **WHEN** the sandbox cannot enforce the restrictions
- **THEN** no worker or test process starts

#### Scenario: Cleanup

- **WHEN** a test is cancelled
- **THEN** no child survives and the workspace cannot be reused until cleanup is verified

#### Scenario: Evidence survives

- **WHEN** a completed workspace is removed
- **THEN** the saved patch and report remain available for review

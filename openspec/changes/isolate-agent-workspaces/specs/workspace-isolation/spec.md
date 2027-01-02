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

- **WHEN** a test or an agent's assignment is cancelled
- **THEN** no process survives, also none that left its process group, and the workspace cannot be reused until cleanup is verified

#### Scenario: Nobody supervises the work

- **WHEN** the time of an assignment is up or OpenSDLC crashes
- **THEN** every process of the assignment ends within a fixed time without a person

#### Scenario: Evidence survives

- **WHEN** a completed workspace is removed
- **THEN** the saved patch and report remain available for review

#### Scenario: Work lost before the export

- **WHEN** a sandbox ends before its patch is saved
- **THEN** the card says that the work is lost, shows no result, and nothing starts again without a person

#### Scenario: Two assignments at once

- **WHEN** two assignments run at the same time
- **THEN** neither can read the files, the credential or the session of the other

#### Scenario: Export too large

- **WHEN** a patch or report is over the size limit
- **THEN** the transfer stops at the limit and nothing of the file is kept

### Requirement: Broker provider credentials

The sandbox SHALL prevent direct access to provider credentials and unapproved destinations.

#### Scenario: Gateway only

- **WHEN** the agent calls an approved mock provider
- **THEN** only the gateway adds the credential and neither worker nor test children can read it in files, process lists or environment

#### Scenario: Denied destination

- **WHEN** a worker requests an unapproved host or bypasses the gateway
- **THEN** no request reaches the destination and no credential is released

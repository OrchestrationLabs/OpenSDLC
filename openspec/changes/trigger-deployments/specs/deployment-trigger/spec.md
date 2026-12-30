## ADDED Requirements

### Requirement: Deploy by risk

The system SHALL trigger a deployment without a person only for a merged low-risk change in an environment set to automatic.

#### Scenario: Low risk

- **GIVEN** production is set to Automatic for low risk
- **WHEN** a merged commit is low risk and every required check passed
- **THEN** the configured pipeline starts once for that commit

#### Scenario: Higher risk

- **WHEN** the merged change is medium, high or critical
- **THEN** nothing starts until the operator presses Deploy for that commit

#### Scenario: Not proven yet

- **WHEN** the operator chooses automatic before the environment has its record of harmless changes
- **THEN** the choice is refused with what is still missing

#### Scenario: Time to stop

- **WHEN** the operator cancels an automatic deployment while it waits
- **THEN** nothing is triggered and the card shows who stopped it

#### Scenario: Daily limit

- **WHEN** the environment has reached its daily number of automatic deployments
- **THEN** the next one waits for a person

#### Scenario: Off by default

- **WHEN** an environment is added
- **THEN** its mode is Off and no pipeline starts

#### Scenario: Risk rises at the merge

- **WHEN** the reviewed patch was low risk and the merged diff touches a migration
- **THEN** it is not deployed automatically

#### Scenario: Unknown risk

- **WHEN** the risk or a required check result is missing
- **THEN** neither the automatic trigger nor the Deploy button is available, and the card shows why

#### Scenario: Not merged

- **WHEN** a change is approved but not merged
- **THEN** no pipeline starts

### Requirement: Trigger once

The system SHALL start at most one pipeline run per commit, environment and decision.

#### Scenario: Lost answer

- **WHEN** GitHub accepts the trigger and the answer is lost
- **THEN** the system finds the run by its operation ID and starts no second one

#### Scenario: Lost answer and no run found

- **WHEN** the answer to a trigger is lost and no pipeline run with its operation ID appears in time
- **THEN** the deployment shows Unknown, nothing is triggered again and the environment stays blocked until the operator says what happened

#### Scenario: Run appears late

- **WHEN** a pipeline run with the operation ID appears after the deployment became Unknown
- **THEN** the card links it and no second one starts

#### Scenario: Older commit

- **WHEN** a newer commit is already deployed to the environment
- **THEN** the older one is not triggered

#### Scenario: Turned off in time

- **WHEN** the operator turns the mode off before the trigger is sent
- **THEN** no pipeline starts

### Requirement: Keep production out of reach

No agent SHALL be able to start a deployment or read its credential.

#### Scenario: An agent asks

- **WHEN** an agent or an issue asks to deploy or calls the pipeline
- **THEN** nothing starts and the attempt is recorded

#### Scenario: Failed pipeline

- **WHEN** a pipeline fails or ends without a clear result
- **THEN** automatic deployment turns off for that environment with the reason, until a person turns it on

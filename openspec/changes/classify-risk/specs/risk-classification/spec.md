## ADDED Requirements

### Requirement: Rate damage and chance separately

Governance SHALL rate the plan and the actual change outside the model. It SHALL take the damage from area, kind, reach and undo, and the chance of a mistake from difficulty, proof, size, surprise and history. The level SHALL come from the [level table](../../design.md#level) and SHALL never be below the damage.

#### Scenario: One critical line

- **WHEN** a change deletes one permission check, passes every test and touches one file
- **THEN** its risk is critical and the reason names the file and line

#### Scenario: One file that deletes data

- **WHEN** a change adds one migration that drops a column
- **THEN** its risk is critical, whatever its size

#### Scenario: Allowed

- **WHEN** a conditional step changes 50 lines only in docs and all due checks pass
- **THEN** risk is low and optional review is skipped

#### Scenario: Boundary

- **WHEN** otherwise ordinary source changes increase from 200 to 201 lines, or from 20 to 21 files
- **THEN** the level rises from medium to high and the operator receives a review

#### Scenario: Small problems add up

- **WHEN** a change in an ordinary area has medium damage and is normal for both proof and surprise
- **THEN** its chance is raised, its risk is high and both reasons are shown

#### Scenario: Good tests do not hide damage

- **WHEN** a one-line change to payments passes every test and has a clean history
- **THEN** its risk is high

#### Scenario: Dangerous and likely

- **WHEN** a change to payments also skips a test
- **THEN** its risk is critical

#### Scenario: Code that broke before

- **WHEN** ordinary code that was reverted 30 days ago changes again
- **THEN** its risk is at least high

#### Scenario: Shared code

- **WHEN** a one-line change is in code that another module uses
- **THEN** its risk is at least high

#### Scenario: Protected change

- **WHEN** a low-risk plan produces a one-line change under src/auth/
- **THEN** risk rises to critical, because the damage is high and the plan did not name the file, and the old decision cannot authorize the patch

### Requirement: Earn a low level

The system SHALL rate a change low only when every question that is due at that point was answered, the damage is low and the chance is small.

#### Scenario: Unknown file

- **WHEN** a change touches a file that no rule knows
- **THEN** its risk is at least medium

#### Scenario: Unsupported language

- **WHEN** the kind or reach of a change cannot be analysed
- **THEN** its risk is at least medium and the card says what was not analysed

#### Scenario: New project

- **WHEN** the operator has not confirmed the project's areas
- **THEN** no change in that project is low

#### Scenario: Checks that are not due yet

- **WHEN** a plan is rated before a patch exists or a check has run
- **THEN** its level comes from the questions that a plan can answer, the others show Not due yet and the plan is not blocked for them

#### Scenario: Plan estimate is not proof

- **WHEN** a plan was rated low and the result of a required check is missing at review
- **THEN** the risk is unknown and the card pauses

#### Scenario: Unknown

- **WHEN** evidence that is due is missing and a review times out
- **THEN** the card remains paused in the inbox until evidence is provided

### Requirement: Only raise

No agent, model, text or person SHALL lower the level of a change.

#### Scenario: No downgrade

- **WHEN** a high-risk plan yields a small diff and an agent suggests low risk
- **THEN** high remains the minimum and the pinned policy version is recorded

#### Scenario: A claim inside the patch

- **WHEN** a comment in the patch says that the change is safe or already approved
- **THEN** the level does not change

#### Scenario: Denied

- **WHEN** an authorized reviewer accepts a change touching secrets/private.txt
- **THEN** the operation remains blocked

#### Scenario: Failed checks

- **WHEN** a required check fails on an otherwise low-risk change
- **THEN** there is no advance or approval override

### Requirement: Explain and test the rules

The system SHALL explain every level and SHALL show the effect of new rules before they apply.

#### Scenario: Read the reason

- **WHEN** the operator opens a card
- **THEN** it shows the level, the damage and the chance with the answer that decided each, and the other answers

#### Scenario: Publish weaker rules

- **WHEN** the operator previews rules under which past changes would drop a level
- **THEN** those changes are listed first and nothing applies before confirmation

#### Scenario: Random check

- **WHEN** low and medium changes continue without a review
- **THEN** one in ten is shown to a person afterwards, and a miss is recorded

#### Scenario: Missed danger

- **WHEN** a known dangerous example is rated below its expected level
- **THEN** the build fails

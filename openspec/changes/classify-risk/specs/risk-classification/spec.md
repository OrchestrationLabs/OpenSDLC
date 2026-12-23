## ADDED Requirements

### Requirement: Classify risk and route reviews

Governance SHALL evaluate both revisions outside the model and apply the strongest applicable restriction.

#### Scenario: Allowed

- **WHEN** a conditional step changes 50 lines only in docs and all due checks pass
- **THEN** risk is low and optional review is skipped

#### Scenario: Boundary

- **WHEN** otherwise ordinary source changes increase from 200 to 201 lines
- **THEN** the level rises from medium to high and the operator receives a review

#### Scenario: Protected change

- **WHEN** a low-risk plan produces a one-line change under src/auth/
- **THEN** risk rises to high and the old decision cannot authorize the patch

#### Scenario: No downgrade

- **WHEN** a high-risk plan yields a small diff and an agent suggests low risk
- **THEN** high remains the minimum and the pinned policy version is recorded

#### Scenario: Denied

- **WHEN** an authorized reviewer accepts a change touching secrets/private.txt
- **THEN** the operation remains blocked

#### Scenario: Unknown

- **WHEN** required evidence is missing and a review times out
- **THEN** the card remains paused in the inbox until evidence is provided

#### Scenario: Failed checks

- **WHEN** a required check fails on an otherwise low-risk change
- **THEN** there is no advance or approval override

#### Scenario: Revocation

- **WHEN** the current operator session is revoked before a decision
- **THEN** the server refuses the decision and the pending review remains unchanged

## ADDED Requirements

### Requirement: Authenticate the local operator

OpenSDLC SHALL require a current operator session and protect every write against cross-site requests.

#### Scenario: Anonymous write

- **WHEN** a caller without a session starts a run
- **THEN** reject before dispatch

#### Scenario: Cross-origin write

- **WHEN** a signed-in request has a foreign origin or lacks the CSRF token
- **THEN** deny it without changing state

#### Scenario: Logout

- **WHEN** the operator signs out with a board and thread open
- **THEN** close both streams and reject old cookies, action tokens and download requests

#### Scenario: Revocation

- **WHEN** the current operator session is revoked before a decision
- **THEN** the server refuses the decision and the pending review remains unchanged

#### Scenario: Authorized action

- **WHEN** a signed-in operator sends a permitted same-origin decision with valid CSRF proof
- **THEN** audit it under the operator ID

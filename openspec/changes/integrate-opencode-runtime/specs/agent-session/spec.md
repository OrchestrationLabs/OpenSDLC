## ADDED Requirements

### Requirement: Bounded dispatch

The adapter SHALL enforce permissions and limits throughout a session.

#### Scenario: Access denied

- **WHEN** a required tool is denied or authorization has expired or been revoked
- **THEN** dispatch is blocked and the missing permission is visible

#### Scenario: Limits reached

- **WHEN** quota, retry allowance or an enforced budget is exhausted
- **THEN** work pauses without another attempt or paid fallback

#### Scenario: Unknown cost

- **WHEN** a provider omits spend
- **THEN** cost stays unknown and work requiring an unverifiable hard cap is blocked

#### Scenario: Sensitive output

- **WHEN** a fake emits a dummy credential
- **THEN** logs and streams redact it and unsafe artifacts cannot be published

### Requirement: Session results

The adapter SHALL preserve the outcome across reconnects.

#### Scenario: Success

- **WHEN** an authorized assignment completes
- **THEN** the caller receives ordered progress and a patch tied to the base commit

#### Scenario: Cancellation

- **WHEN** the client reconnects after cancellation and a late success arrives
- **THEN** the run remains cancelled and schedules no further work

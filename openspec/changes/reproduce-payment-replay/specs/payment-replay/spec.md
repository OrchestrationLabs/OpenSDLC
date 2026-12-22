## ADDED Requirements

### Requirement: Independent replay check

The fixture SHALL distinguish a duplicate event from a new payment.

#### Scenario: Baseline fails

- **WHEN** the same event is delivered twice to the faulty fixture
- **THEN** the test fails and reports two notifications instead of one

#### Scenario: Independent review

- **WHEN** the patch is applied to a fresh copy and event A is sent twice followed by B
- **THEN** the check passes only with one notification for A and one for B

# Verify approval recovery

- [ ] 1.1 Start the two-day v0.1 spike after Phase 0. Build a common harness for a plain PostgreSQL state machine and an Elsa wait adapter.
- [ ] 1.2 Run identical [scenarios](specs/approval-recovery/spec.md) on both. Pin v2, publish v3, upgrade packages, restart and verify the original wait.
- [ ] 1.3 Race two approvals. Crash before and after commit. Verify one logical continuation, one fake assignment and rejection of stale evidence or revoked access.
- [ ] 1.4 Disable adapter reads and reconstruct the run. Test assembly boundaries for leaked Elsa types.
- [ ] 1.5 Record versions, timings, evidence and comparison in [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md). After peer review mark Accepted or Rejected and name the selected implementation.

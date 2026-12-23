# Verify approval recovery

Start after [Phase 0](../../../docs/ROADMAP.md#phase-0).

- [ ] 1.1 Create a synthetic review on v2 with a fake agent that counts assignments.
- [ ] 1.2 Connect the Elsa adapter. Save the wait in PostgreSQL, publish v3, upgrade, restart and verify the original review.
- [ ] 1.3 Race two approvals, restart after delivery before acknowledgement and replay. Assert one continuation and one assignment.
- [ ] 1.4 Test stale evidence and revoked permissions with zero assignments.
- [ ] 1.5 Record versions, commands and results for each [scenario](specs/approval-recovery/spec.md). Ask a second contributor to reproduce them.

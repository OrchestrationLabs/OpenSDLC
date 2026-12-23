# Verify approval recovery

- [ ] 1.1 After Phase 0, allow two developer-days for the entire Elsa trial. If time expires before all gates pass, record a failed gate and move to Temporal. Build a route in Elsa at runtime from operator-defined columns. Change the order and destinations without recompiling. Keep engine types behind the adapter.
- [ ] 1.2 Start v2, publish v3 and confirm only new runs use v3. At both the question and approval waits restart the host and upgrade pinned packages. Resume each original wait on v2.
- [ ] 1.3 Race two approvals. Crash before and after commit. Verify one decision, one continuation and one fake assignment. Reject stale evidence and revoked access.
- [ ] 1.4 Cancel at each wait and during work. Verify late replies cannot restart it. Rebuild the board from events.
- [ ] 1.5 Only if Elsa fails a gate, repeat the full [suite](specs/approval-recovery/spec.md) with Temporal. Stop if both fail. Never build a substitute engine.
- [ ] 1.6 Record candidate versions, steps, pass/fail evidence per gate and selected engine in [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md). After independent reproduction mark the decision Accepted or Rejected.

# Verify approval recovery

- [ ] 1.1 After Phase 0, allow two developer-days for the entire Wolverine trial. If time expires before all gates pass, record a failed gate and move to Temporal. Run a route in one generic saga at runtime from operator-defined columns. Change the order and destinations without recompiling. Keep Wolverine types out of `Domain`.
- [ ] 1.2 Start v2, publish v3 and confirm only new runs use v3. At both the question and approval waits restart the host and upgrade pinned packages. Resume each original wait on v2.
- [ ] 1.3 Race two approvals. Crash before and after commit. Verify one decision, one continuation and one fake assignment. Reject stale evidence and revoked access.
- [ ] 1.4 Cancel at each wait and during work. Verify late replies cannot restart it. Rebuild the board from events.
- [ ] 1.5 Pass the six [failure gates](specs/approval-recovery/spec.md): kill the host mid-step, silence an agent, send a message that always fails, complete two assignments together, deliver a stale reply and restart with a timeout pending.
- [ ] 1.6 Rebuild the board from run events after a restart, once with Marten and once with EF Core saga storage and an events table. Record which is simpler.
- [ ] 1.7 Only if Wolverine fails a gate, repeat the full [suite](specs/approval-recovery/spec.md) with Temporal. Stop if both fail. Never grow the saga into a general engine.
- [ ] 1.8 Record candidate versions, steps, pass/fail evidence per gate and selected runtime in [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md). After independent reproduction mark the decision Accepted or Rejected.

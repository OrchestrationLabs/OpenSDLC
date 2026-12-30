# Verify approval recovery

## Trial

Allow two developer-days after Phase 0. The trial answers one question: can one generic saga run operator-defined columns and survive the six failures?

- [x] 1.1 Run a route in one generic Wolverine saga at runtime from operator-defined columns. Change the order and destinations without recompiling. Keep Wolverine types out of `Domain`.
- [x] 1.2 Pass the six [failure gates](specs/approval-recovery/spec.md) with fakes: kill the host mid-step, silence an agent, send a message that always fails, complete two assignments together, deliver a stale reply and restart with a timeout pending. Give each fault its own named fake. For the kill and the restart, start a fresh host on the same PostgreSQL database.
- [x] 1.3 Not needed, because [every gate passed](../../../trials/WorkflowRuntime/README.md#result). If a gate fails or time expires first, record a failed trial and repeat 1.1 and 1.2 with Temporal. Stop if both fail. Never grow the saga into a general engine.
- [ ] 1.4 Record candidate versions, steps, pass/fail evidence per gate and the selected runtime in [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md). After independent reproduction mark the decision Accepted or Rejected.

## After acceptance

Build these on the accepted runtime. No time box applies.

- [ ] 2.1 Start v2, publish v3 and confirm only new runs use v3. At both the question and approval waits restart the host and upgrade pinned packages. Resume each original wait on v2.
- [ ] 2.2 Race two approvals. Crash before and after commit. Verify one decision, one continuation and one fake assignment. Reject stale evidence and revoked access.
- [ ] 2.3 Cancel at each wait and during work. Verify late replies cannot restart it. Rebuild the board from events.
- [ ] 2.4 Rebuild the board from run events after a restart, once with Marten and once with EF Core saga storage and an events table. Record which is simpler.
- [ ] 2.5 Run the remaining [scenarios](specs/approval-recovery/spec.md). If one cannot pass on the accepted runtime, reopen ADR 0002.
- [ ] 2.6 Wire [mutation testing](../../../AGENTS.md#mutation-testing): Stryker.NET on `Domain` code and StrykerJS on UI logic. Pin both versions. Record the first scores and whether the Microsoft Testing Platform runner, still a preview in Stryker.NET, gives stable results.
- [ ] 2.7 Let Wolverine's EF Core middleware commit each handler with its outgoing messages. Remove the save from every store. Prove two writes in one use case roll back together.
- [ ] 2.8 Build the saga in Execution and delete `trials/WorkflowRuntime/`. First allow public handlers, sagas and messages in [ADR 0014](../../../docs/adr/0014-module-structure.md), with an architecture test that no other module uses them. Move Npgsql and the `Microsoft.Extensions` pins to version 11. Generate the handler code at build time, so that production compiles nothing.
- [ ] 2.9 Close the gaps [the trial showed](../../../trials/WorkflowRuntime/README.md#what-it-showed). Store the run before sending its first message. Keep exception messages out of Wolverine's log and dead-letter table, and cover both in the test that searches for private text. Keep the expected timeout of a finished stage off the board.
- [ ] 2.10 Resume as the [design](design.md#run-saga) says. Prove that Resume starts no second agent while the first may still be working.

# Recover interrupted agent work

Requires [verified waits](../resume-approved-run/tasks.md) and [OpenCode](../integrate-opencode-runtime/tasks.md).

- [ ] 1.1 Have Execution queue the restricted adapter call via [durable delivery](design.md#dispatch). Inject both crashes using a fake first.
- [ ] 1.2 Repeat with authorized live access. Count edits, assignments and remaining limits. Document manual recovery when reconnect fails.
- [ ] 1.3 Record commands, versions, limits and results for the [scenarios](specs/dispatch-recovery/spec.md). Have another contributor reproduce them.

## Durable dispatch

- [ ] 2.1 Test the Wolverine inbox and outbox, or Temporal activities and database handoffs on fallback, with explicit retry policies, attempt ID checks and cancellation.
- [ ] 2.2 Test rollback, restart, competing handlers and stale completions against PostgreSQL. Record queue delay and contention.

## Stuck runs

- [ ] 3.1 Schedule a timeout for every wait that is not an [open human wait](design.md#stuck-runs). Pause the run when it fires.
- [ ] 3.2 Check on a schedule that each unfinished run has a message in flight, a scheduled timeout or an open human wait. Pause any run with none and show the reason. Verify a healthy wait, an open question and an already paused run are left alone.

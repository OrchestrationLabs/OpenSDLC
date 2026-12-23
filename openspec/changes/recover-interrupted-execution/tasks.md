# Recover interrupted agent work

Requires [verified waits](../resume-approved-run/tasks.md) and [OpenCode](../integrate-opencode-runtime/tasks.md).

- [ ] 1.1 Have Execution queue the restricted adapter call via [engine-specific delivery](design.md#dispatch). Inject both crashes using a fake first.
- [ ] 1.2 Repeat with authorized live access. Count edits, assignments and remaining limits. Document manual recovery when reconnect fails.
- [ ] 1.3 Record commands, versions, limits and results for the [scenarios](specs/dispatch-recovery/spec.md). Have another contributor reproduce them.

## Durable dispatch

- [ ] 2.1 Test the Elsa outbox and hosted worker or Temporal activities and database handoffs with bounded retries, lease checks and cancellation.
- [ ] 2.2 Test rollback, restart, competing workers and stale completions against PostgreSQL. Record queue delay and contention.

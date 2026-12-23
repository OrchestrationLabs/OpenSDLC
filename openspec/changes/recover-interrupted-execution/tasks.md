# Recover interrupted agent work

Requires [Elsa approval](../resume-approved-run/tasks.md) and [OpenCode](../integrate-opencode-runtime/tasks.md).

- [ ] 1.1 Have an Elsa activity queue the restricted adapter call through the outbox. Inject both crashes using a fake first.
- [ ] 1.2 Repeat with authorized live access. Count edits, assignments and remaining limits. Document manual recovery when reconnect fails.
- [ ] 1.3 Record commands, versions, limits and results for the [scenarios](specs/dispatch-recovery/spec.md). Have another contributor reproduce them.

## Durable dispatch

- [ ] 2.1 Implement the PostgreSQL outbox and hosted worker with bounded retries, lease checks and cancellation.
- [ ] 2.2 Test rollback, restart, competing workers and stale completions against PostgreSQL. Record queue delay and contention.

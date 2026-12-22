# Architecture decision records

[Documentation](../README.md) · [Architecture](../ARCHITECTURE.md#decisions) · [Proposals](../README.md#proposals)

Read the relevant record before changing a design. A proposed decision still needs testing.

- [0001 · One .NET application](0001-modular-monolith.md) — Proposed
- [0002 · Workflow recovery](0002-workflow-orchestration.md) — Proposed
- [0003 · OpenCode sessions](0003-opencode-integration.md) — Proposed
- [0004 · Switching agent runtimes](0004-provider-agnostic-agent-runtime.md) — Proposed
- [0005 · Human approval](0005-human-in-the-loop.md) — Proposed
- [0006 · Workspace isolation](0006-workspace-isolation.md) — Proposed

## When to add an ADR

- Add a record for a new architectural choice, such as a new runtime, storage model, permission boundary or recovery guarantee. Routine fixes need none.
- Refine an existing proposal in place. To replace an accepted decision, add a new record, link both ways and mark the old one superseded once the replacement is accepted.
- Use the next unused number and a short name, such as `0007-topic.md`. Start as **Proposed**. Summarize the choice, alternatives, consequences and a test in three bullets.
- Link the record here and from the affected guide. Reference it in the PR.
- Before accepting or rejecting, record the author, reviewer, versions, reproduction steps, evidence and outcome. Have another contributor reproduce the result before acceptance.

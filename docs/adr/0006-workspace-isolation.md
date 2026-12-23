# Where can an agent edit files and run tests?

**ADR 0006 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/isolate-agent-workspaces/specs/workspace-isolation/spec.md)

- **Decision** — Ask OpenCode for a disposable worktree per writer when supported. OpenSDLC verifies the base commit and saves the patch and test results before cleanup.
- **Why** — A worktree protects unfinished edits but shares Git metadata. Restrict that metadata or export a snapshot. Sandbox agents and tests. Block execution if isolation fails.
- **Check** — Compare restricted containers with stronger, slower VMs. Verify the original checkout stays intact, a marker outside is unreadable and cancellation stops child processes.

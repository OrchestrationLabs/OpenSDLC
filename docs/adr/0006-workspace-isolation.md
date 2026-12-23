# Where do edits and tests run?

**ADR 0006 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/isolate-agent-workspaces/tasks.md)

- **Decision** — For v0.1 use a restricted, non-root Linux container with a disposable copy of the exact commit. No host checkout, shared Git metadata or Docker socket.
- **Why** — A worktree alone cannot isolate processes. A VM offers a stronger boundary at higher cost. Block execution if container restrictions fail.
- **Check** — Verify host markers and credentials stay inaccessible, cancellation stops children and screened results survive cleanup.

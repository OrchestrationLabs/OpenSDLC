# Where do edits and tests run?

**ADR 0006 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/isolate-agent-workspaces/tasks.md)

- **Decision** — Try [OpenShell](https://github.com/ai-openshell/openshell) first. OpenCode and tools run inside the sandbox. Its gateway holds real credentials and injects them only for approved endpoints.
- **Why** — A worktree cannot isolate processes. Fall back to a restricted non-root Linux container only with equivalent isolation and a trusted credential proxy. Otherwise block live work.
- **Check** — Prove secret isolation, denied egress, child cancellation and screened export on each supported platform. Keep host files, shared Git metadata and Docker sockets out.

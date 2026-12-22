# Keep agent edits outside the original checkout

## Context

[ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Verify the base revision. Test worktree creation and removal with a pinned OpenCode version. Restrict shared metadata or use an exported snapshot.
- Keep credentials outside worker access. Collect a screened patch and report before cleanup. Quarantine uncertain workspaces.

# Keep agent edits outside the original checkout

## Context

[ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Verify the base revision. Test worktree creation and removal with a pinned OpenCode version. Restrict shared metadata or use an exported snapshot.
- Keep credentials outside worker access. Collect a screened patch and report before cleanup. Quarantine uncertain workspaces.

## Access and cleanup

- Bind local services to loopback. Authenticate users and guard writes against cross-origin requests. Issues, files, model output and tool responses cannot grant permission.
- Restrict files, processes, network access and credentials. Exclude the host home directory, database credentials, Docker socket and production or publishing secrets.
- Stop child processes. Save the actual patch and test evidence before cleanup. Redact before storage or streaming. Preserve the plan, commit and evidence for pending reviews.
- Keep metadata in PostgreSQL. Store content by hash under a controlled root. Check type, size, path and schema. Record producer, parent hashes, base commit, run, stage and attempt.
- Measure latency, failures, interventions and usage. Expire logs and workspaces without losing pending evidence.

[Workspace isolation](../../../docs/adr/0006-workspace-isolation.md) · [Isolation tests](specs/workspace-isolation/spec.md)

# ADR 0006 · Isolate edits and test execution

**Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

## Context

Both generated code and repository test scripts can modify files or access credentials. A separate checkout alone still inherits host privileges.

## Proposal

Prepare a disposable working copy from the pinned base revision. Run edits and tests with restricted mounts, credentials, process rights and network access. Export the reviewed diff and selected evidence through a controlled path.

## Alternatives

Editing the operator checkout risks unrelated changes. A worktree alone separates Git state but leaves host resources reachable. A dedicated VM offers stronger separation at higher startup cost.

## Consequences

Workspace setup and cleanup add latency. Retain the evidence needed for review before disposal. Block execution if the requested isolation cannot be provided.

## How to validate

Use a synthetic repository and a harmless marker outside the workspace. Verify the marker is inaccessible, the original checkout stays clean, the diff survives cleanup and cancellation leaves no running child process.

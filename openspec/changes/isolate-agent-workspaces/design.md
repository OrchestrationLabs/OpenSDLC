# Keep agent edits outside the original checkout

## Context

[ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Export a snapshot of the verified base into a disposable [OpenShell sandbox](../../../docs/adr/0006-workspace-isolation.md). No host checkout or shared Git metadata. Run edits and tests as non-root with network denied by default. Enforce CPU, memory, process and disk limits. Name each one in every request, because OpenShell sets no limit for processors, memory or disk by default. Run OpenCode and its tools inside. Allow model requests only via the [gateway](../../../docs/INTEGRATIONS.md#provider-access). Run checks without provider access. Apply the same restrictions to the fallback container.
- End the work when its time is up or OpenSDLC stops. OpenShell's own time limit ends only the waiting.
- Save the patch and the report before a stop. When a sandbox ends first, its work is lost: say so on the card, and wait for a person.
- Keep credentials outside worker access. Collect a screened patch and report before cleanup. Quarantine uncertain workspaces.

## Access and cleanup

- Issues, files, model output and tool responses cannot grant permission.
- Restrict files, processes, network access and credentials. Exclude the host home directory, database credentials, Docker socket and production or publishing secrets.
- Stop child processes. Save the actual patch and test evidence before cleanup. Redact before storage or streaming. Preserve the plan, commit and evidence for pending reviews.
- Keep metadata in PostgreSQL. Store content by hash under a controlled root. Check type, size, path and schema. Record producer, parent hashes, base commit, run, stage and attempt.
- Measure latency, failures, interventions and usage. Expire logs and workspaces without losing pending evidence.

[Workspace isolation](../../../docs/adr/0006-workspace-isolation.md) · [Isolation tests](specs/workspace-isolation/spec.md)

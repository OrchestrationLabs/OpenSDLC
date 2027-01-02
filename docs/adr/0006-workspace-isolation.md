# Where do edits and tests run?

**ADR 0006 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/isolate-agent-workspaces/tasks.md)

- **Decision** — Try [OpenShell](https://github.com/ai-openshell/openshell) first. OpenCode and tools run inside the sandbox. Its gateway holds real credentials and injects them only for approved endpoints.
- **Why** — A worktree cannot isolate processes. Fall back to a restricted non-root Linux container only with equivalent isolation and a trusted credential proxy. Otherwise block live work.
- **Check** — Prove secret isolation, denied egress, child cancellation and screened export on each supported platform. Keep host files, shared Git metadata and Docker sockets out.

## Trial result

**OpenShell 0.1.15 passed on Linux, with conditions**, on 2026-12-31 with a mock provider. The [trial](../../trials/WorkspaceIsolation/README.md) holds the steps, the evidence per probe and what was not tested.

- **Held** — Host files, the injected credential, denied network access, the end of every process after a cancel, and the export, for the worker and its children.
- **Failed** — OpenShell limits neither the number of model requests nor the time of an assignment. Work goes on without supervision when OpenSDLC crashes. OpenSDLC must [add both limits](../../openspec/changes/isolate-agent-workspaces/tasks.md) before a live agent runs. For the requests, try OpenShell's [middleware](https://docs.nvidia.com/openshell/latest/extensibility/supervisor-middleware) before a broker of our own.
- **Gap** — A provider that repeats the credential in an answer hands it to the worker, because OpenShell does not screen answers. So approve only the provider's own official address, never a proxy or a test server that echoes requests, and use a key that can be revoked and has a spending limit.
- **Only if requested** — Processors, memory and disk have no limit by default. The limit on the disk keeps the workspace in memory.

The decision stays Proposed until a second person repeats the trial.

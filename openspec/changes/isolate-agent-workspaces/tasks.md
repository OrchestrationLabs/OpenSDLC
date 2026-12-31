# Keep agent edits outside the original checkout

1.1 to 1.3 and most of 1.4 are done on Linux in the [trial](../../../trials/WorkspaceIsolation/README.md).

- [x] 1.1 Start alongside the adapter spikes with a dirty fixture, harmless host marker and dummy provider. Pin OpenShell [v0.1.15](https://github.com/ai-openshell/packages/releases/tag/v0.1.15) from its Linux packages, because v0.1.14 has no Docker driver. Set [OPENSHELL_TELEMETRY_ENABLED=false](https://docs.nvidia.com/openshell/latest/observability/telemetry) on the gateway before startup. Verify telemetry stays off.
- [x] 1.2 Use the CLI or gateway API from .NET to create the sandbox, stream screened output, cancel work and export a screened patch. Record setup and teardown times.
- [x] 1.3 Check both worker and test children. Inspect environment, files and process list for the dummy secret. Verify injection only at an approved mock endpoint. Block an unapproved host and direct egress.
- [ ] 1.4 Verify host isolation, resource limits, startup failure, normal cleanup, child termination and preserved evidence in the [scenarios](specs/workspace-isolation/spec.md).
  Open: 1.7 and 1.8, and nothing yet blocks reuse of a workspace before its cleanup is verified.
- [ ] 1.5 Require evidence only on platforms available to contributors or CI. Linux CI can cover Linux.
  - **Windows with WSL 2** — Mark live runs supported only if all sandbox checks pass. Otherwise document live runs as unsupported, including when untested.
  - **Apple Silicon macOS** — Leave unverified until a contributor can test it. This does not block release.
- [ ] 1.6 If OpenShell fails, repeat every security gate with the restricted container and equivalent broker. Block live edits until verified. Record commands, versions, platforms, restrictions and results in [ADR 0006](../../../docs/adr/0006-workspace-isolation.md). After independent reproduction mark Accepted or Rejected.
  On Linux the restricted container is not needed. The limit on model requests is [task 2.1 of the OpenCode change](../integrate-opencode-runtime/tasks.md#safeguards).

Finish these before a live agent runs. The trial showed that OpenShell does neither.

- [ ] 1.7 End the work when its time is up, and when OpenSDLC crashes. For a crash, first try to end the gateway together with OpenSDLC, because without a gateway the work freezes at once and ends after a minute. Test both with a detached child process. After a restart, find and delete every sandbox that no run owns.
- [ ] 1.8 Refuse to start a sandbox without limits on processors, memory, processes and disk, or with a policy folder that does not exist. Export single files only, with a size limit, and never open a link.

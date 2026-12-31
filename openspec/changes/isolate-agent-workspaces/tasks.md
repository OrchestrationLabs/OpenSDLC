# Keep agent edits outside the original checkout

The Linux part of 1.1 to 1.4 is done in the [trial](../../../trials/WorkspaceIsolation/README.md).

- [x] 1.1 Start alongside the adapter spikes with a dirty fixture, harmless host marker and dummy provider. Pin OpenShell [v0.1.15](https://github.com/ai-openshell/packages/releases/tag/v0.1.15) from its Linux packages, because v0.1.14 has no Docker driver. Set [OPENSHELL_TELEMETRY_ENABLED=false](https://docs.nvidia.com/openshell/latest/observability/telemetry) on the gateway before startup. Verify telemetry stays off.
- [x] 1.2 Use the CLI or gateway API from .NET to create the sandbox, stream screened output, cancel work and export a screened patch. Record setup and teardown times.
- [x] 1.3 Check both worker and test children. Inspect environment, files and process list for the dummy secret. Verify injection only at an approved mock endpoint. Block an unapproved host and direct egress.
- [ ] 1.4 Verify host isolation, resource limits, startup failure, normal cleanup, child termination and preserved evidence in the [scenarios](specs/workspace-isolation/spec.md).
  Open: work goes on after OpenSDLC crashes or a time limit passes, a policy folder that does not exist is skipped without a warning, and nothing yet blocks reuse of a workspace before its cleanup is verified.
- [ ] 1.5 Require evidence only on platforms available to contributors or CI. Linux CI can cover Linux.
  - **Windows with WSL 2** — Mark live runs supported only if all sandbox checks pass. Otherwise document live runs as unsupported, including when untested.
  - **Apple Silicon macOS** — Leave unverified until a contributor can test it. This does not block release.
- [ ] 1.6 If OpenShell fails, repeat every security gate with the restricted container and equivalent broker. Block live edits until verified. Record commands, versions, platforms, restrictions and results in [ADR 0006](../../../docs/adr/0006-workspace-isolation.md). After independent reproduction mark Accepted or Rejected.
  From the Linux trial, only the broker is needed. It must count model requests and end them at a limit, because OpenShell cannot. The restricted container is not needed.

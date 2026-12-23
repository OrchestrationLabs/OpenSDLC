# Keep agent edits outside the original checkout

- [ ] 1.1 Start alongside the adapter spikes with a dirty fixture, harmless host marker and dummy provider. Pin OpenShell [v0.1.14](https://github.com/ai-openshell/openshell/releases/tag/v0.1.14). Set [OPENSHELL_TELEMETRY_ENABLED=false](https://docs.nvidia.com/openshell/latest/observability/telemetry) on the gateway before startup. Verify telemetry stays off.
- [ ] 1.2 Use the CLI or gateway API from .NET to create the sandbox, stream screened output, cancel work and export a screened patch. Record setup and teardown times.
- [ ] 1.3 Check both worker and test children. Inspect environment, files and process list for the dummy secret. Verify injection only at an approved mock endpoint. Block an unapproved host and direct egress.
- [ ] 1.4 Verify host isolation, resource limits, startup failure, normal cleanup, child termination and preserved evidence in the [scenarios](specs/workspace-isolation/spec.md).
- [ ] 1.5 Require evidence only on platforms available to contributors or CI. Linux CI can cover Linux.
  - **Windows with WSL 2** — Mark live runs supported only if all sandbox checks pass. Otherwise document live runs as unsupported, including when untested.
  - **Apple Silicon macOS** — Leave unverified until a contributor can test it. This does not block release.
- [ ] 1.6 If OpenShell fails, repeat every security gate with the restricted container and equivalent broker. Block live edits until verified. Record commands, versions, platforms, restrictions and results in [ADR 0006](../../../docs/adr/0006-workspace-isolation.md). After independent reproduction mark Accepted or Rejected.

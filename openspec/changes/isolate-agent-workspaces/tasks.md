# Keep agent edits outside the original checkout

Start the container spike alongside the two adapter spikes after [Phase 0](../../../docs/ROADMAP.md#phase-0). Use synthetic commands without OpenCode.

- [ ] 1.1 Isolate workers and test children before any live edits. Prepare a dirty synthetic checkout, a harmless marker and dummy credentials.
- [ ] 1.2 Test startup failure, normal cleanup and cancellation. Measure setup and teardown time.
- [ ] 1.3 Record commands, versions, limits and results for the [scenarios](specs/workspace-isolation/spec.md). Have another contributor reproduce them.

- [ ] 1.4 Record the platform, container restrictions, cleanup and evidence in [ADR 0006](../../../docs/adr/0006-workspace-isolation.md). After review mark Accepted or Rejected. Block live edits until isolation passes.

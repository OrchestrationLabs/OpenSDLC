# Keep agent edits outside the original checkout

Start after [Phase 0](../../../docs/ROADMAP.md#phase-0).

- [ ] 1.1 Isolate workers and test children before any live edits. Prepare a dirty synthetic checkout, a harmless marker and dummy credentials.
- [ ] 1.2 Test startup failure, normal cleanup and cancellation. Measure setup and teardown time.
- [ ] 1.3 Record commands, versions, limits and results for the [scenarios](specs/workspace-isolation/spec.md). Have another contributor reproduce them.

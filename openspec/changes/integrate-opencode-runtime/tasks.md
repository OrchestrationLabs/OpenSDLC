# Run a restricted OpenCode session

- [ ] 0.1 **First v0.1 spike** — Pin OpenCode. Probe streaming, question events and replies, mid-session input, pause and abort with synthetic data. Start with protocol fixtures. Require explicit access for live probes and [verified isolation](../isolate-agent-workspaces/tasks.md) before any live edit or test execution. Never treat a fake as proof.
- [ ] 0.2 Record version, commands, results and fallback per capability in [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md). Have a peer reproduce the evidence and mark the proposal Accepted or Rejected. Keep unverified controls disabled.

- [ ] 1.1 Connect the OpenCode adapter. Run contract and failure tests with a fake. Verify zero dispatch for rejected requests.
- [ ] 1.2 With explicit authorization, verify OpenCode inside OpenShell with gateway injection using a dummy credential first. Then compare live streaming, cancellation and patch collection against the fake.
- [ ] 1.3 From the .NET host, reach the OpenCode API inside OpenShell. Disconnect, then rejoin the original session by ID. Verify no second edit starts. If the session cannot be confirmed, pause for manual inspection.
- [ ] 1.4 Record commands, versions, limits and results for the [scenarios](specs/agent-session/spec.md). Have another contributor reproduce them.

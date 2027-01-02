# Run a restricted OpenCode session

- [ ] 0.1 **First v0.1 spike** — Pin OpenCode. Probe streaming, question events and replies, mid-session input, pause and abort with synthetic data. Check how it shortens a long session, whether the assignment and the approved plan survive that, and whether it reports token use. Start with protocol fixtures. Require explicit access for live probes and [verified isolation](../isolate-agent-workspaces/tasks.md) before any live edit or test execution. Never treat a fake as proof.
  Offline part done with OpenCode 1.19.6 in the [trial](../../../trials/AgentRuntime/README.md). Still open: repeat streaming, questions, input during work, shortening and token use with a live model, after access and isolation are cleared.
- [ ] 0.2 Record version, commands, results and fallback per capability in [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md). Have a peer reproduce the evidence and mark the proposal Accepted or Rejected. Keep unverified controls disabled.

- [ ] 1.1 First extend the agent port for [ADR 0003](../../../docs/adr/0003-opencode-integration.md). Starting returns the runtime's session ID, so the caller can save it. An inspection by operation answers running, ended or unknown. Prove both with the fake. A lost reply makes the caller repeat an answer, so the adapter must recognise it and not send it twice. Limit how many agents work at once, and end their work in order when the application stops. When the operator removes a run, let the runtime forget it too. Today the fake keeps its copy until a restart. Then connect the OpenCode adapter. Run contract and failure tests with a fake. Verify zero dispatch for rejected requests.
- [ ] 1.2 Test the adapter's HTTP calls against [WireMock.Net](https://github.com/wiremock/WireMock.Net), a local fake server. Cover a slow reply, an error status, a malformed body and a connection that drops after the request arrives. Add the package with this task and pin its version.
- [ ] 1.3 After [operator authentication](../authenticate-local-operator/tasks.md) and with explicit authorization, verify OpenCode inside OpenShell with gateway injection using a dummy credential first. Then compare live streaming, cancellation and patch collection against the fake.
- [ ] 1.4 From the .NET host, reach the OpenCode API inside OpenShell. Disconnect, then rejoin the original session by ID. Verify no second edit starts. If the session cannot be confirmed, pause for manual inspection.
- [ ] 1.5 Record commands, versions, limits and results for the [scenarios](specs/agent-session/spec.md). Have another contributor reproduce them.

## Safeguards

Finish 2.1 to 2.4, and [1.7 to 1.10 of the isolation change](../isolate-agent-workspaces/tasks.md), before 1.3 uses a live model. The [design](design.md#safeguards) gives the reasons.

- [ ] 2.1 Limit model requests per assignment with OpenShell middleware, or with a broker if that does not work. Record which and why in [ADR 0006](../../../docs/adr/0006-workspace-isolation.md). Let a fake provider end every reply early, stop the adapter and count the requests that arrive. Stop the counter and verify that no request gets through.
- [ ] 2.2 Give every assignment its own server, sandbox and password. Let a fake agent read the password and approve its own request. Verify that it still reaches nothing that the sandbox forbids, and no other assignment.
- [ ] 2.3 Cancel by ending the sandbox. Leave a detached process and a stubborn one behind. Verify that both are gone before the run shows Cancelled or a replacement starts.
- [ ] 2.4 Start one operation several times at once and count one session. Crash the server during the work, repeat the start and verify that nothing runs twice.
- [ ] 2.5 Verify that the approved plan survives a shortened session with a live model.

# Can a team switch agent runtimes without rebuilding its board?

**ADR 0004 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/integrate-opencode-runtime/specs/agent-session/spec.md)

- **Decision** — Keep provider details in adapters. Each stage lists required abilities. Block the run before dispatch if one is missing.
- **Why** — Provider payloads would tie the board to one API. Assuming all runtimes behave alike hides gaps such as missing cancellation support.
- **Check** — Maintain a capability matrix. Run the same contract tests with a fake and OpenCode. Remove cancellation and verify no work starts. Test a second runtime before claiming portability.

## OpenCode capability matrix

**Proposed** · OpenCode 1.19.6 was [probed offline](../../trials/AgentRuntime/README.md) on 2026-12-30 with a fake model. The trial holds the commands, the evidence per row and what the port must change. A second person must reproduce it, and a live model is still untested. Accept the adapter only if required operations pass and unsupported features fail closed. Reject it if required gaps remain. Do not infer support from the fake.

| Probe | Result | Until verified |
| --- | --- | --- |
| Stream ordered progress | Offline: ordered. A reconnected client misses events and must read the stored messages | Require evidence before live streaming |
| Ask and accept a correlated answer | Offline: works once. A repeated answer is refused. A server restart loses an open question | Block stages requiring questions |
| Accept mid-session input | Offline: works. The model sees it at its next request | Queue until the next safe point in the same attempt |
| Pause and resume | Not supported. Only an abort followed by new input | Wait for a safe boundary |
| Abort and confirm stop | Offline: partly. The shell and its child end. A detached process survives, and the reply is always `true` | Block work requiring cancellation |
| Keep the assignment and the approved plan when a long session is shortened | Offline: not guaranteed. Only what the summary repeats survives. Shortening can be turned off, or the plan kept in an instructions file | Keep each session short enough that nothing is shortened |
| Repeat a start after a crash | Offline: unsafe. Interrupted work runs again, and simultaneous starts create a session each | Inspect the session, then pause for a person |
| Report token use | Offline: works. Missing numbers look like zero, and a reply that ends early is requested again without a limit | Enforce time and attempt limits only |
| OpenCode runs inside OpenShell with injected provider credentials | Offline: works on Linux in the [isolation trial](../../trials/WorkspaceIsolation/README.md) | Block live access until gateway-only injection is verified |
| Host reaches the OpenCode API inside the sandbox and rejoins a session after a disconnect | Offline: works through `openshell forward service`. An exposed service cannot carry the password | Pause for manual inspection |

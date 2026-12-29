# Can a team switch agent runtimes without rebuilding its board?

**ADR 0004 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/integrate-opencode-runtime/specs/agent-session/spec.md)

- **Decision** — Keep provider details in adapters. Each stage lists required abilities. Block the run before dispatch if one is missing.
- **Why** — Provider payloads would tie the board to one API. Assuming all runtimes behave alike hides gaps such as missing cancellation support.
- **Check** — Maintain a capability matrix. Run the same contract tests with a fake and OpenCode. Remove cancellation and verify no work starts. Test a second runtime before claiming portability.

## OpenCode capability matrix

**Proposed** · Version and evidence pending the [first spike](../../openspec/changes/integrate-opencode-runtime/tasks.md). Record the pinned version, commands, observed events and redacted results per row. Accept the adapter only if required operations pass and unsupported features fail closed. Reject it if required gaps remain. Do not infer support from the fake.

| Probe | Result | Until verified |
| --- | --- | --- |
| Stream ordered progress | Untested | Require evidence before live streaming |
| Ask and accept a correlated answer | Untested | Block stages requiring questions |
| Accept mid-session input | Untested | Queue until the next safe point in the same attempt |
| Pause and resume | Untested | Wait for a safe boundary |
| Abort and confirm stop | Untested | Block work requiring cancellation |
| Keep the assignment and the approved plan when a long session is shortened | Untested | Keep each session short enough that nothing is shortened |
| Report token use | Untested | Enforce time and attempt limits only |
| OpenCode runs inside OpenShell with injected provider credentials | Untested | Block live access until gateway-only injection is verified |
| Host reaches the OpenCode API inside the sandbox and rejoins a session after a disconnect | Untested | Pause for manual inspection |

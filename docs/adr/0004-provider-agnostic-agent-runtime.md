# Can a team switch agent runtimes without rebuilding its board?

**ADR 0004 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/integrate-opencode-runtime/specs/agent-session/spec.md)

- **Decision** — Keep provider details in adapters. Each stage lists required abilities. Block the run before dispatch if one is missing.
- **Why** — Provider payloads would tie the board to one API. Assuming all runtimes behave alike hides gaps such as missing cancellation support.
- **Check** — Maintain a capability matrix. Run the same contract tests with a fake and OpenCode. Remove cancellation and verify no work starts. Test a second runtime before claiming portability.

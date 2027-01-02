# Run a restricted OpenCode session

## Context

[ADR 0003](../../../docs/adr/0003-opencode-integration.md) · [ADR 0004](../../../docs/adr/0004-provider-agnostic-agent-runtime.md) · [ADR 0006](../../../docs/adr/0006-workspace-isolation.md) · [Architecture](../../../docs/ARCHITECTURE.md)

## Decisions

- Pin the runtime and verify [provider access](../../../docs/INTEGRATIONS.md#provider-access) first. Run OpenCode inside the sandbox. Only its gateway may attach credentials to approved requests.
- Map provider events to the shared contract. Keep session IDs and sanitized diagnostics. Separate fake and live results.

## Safeguards

The [offline trial](../../../trials/AgentRuntime/README.md) showed what OpenCode does not protect against. OpenSDLC does it outside OpenCode.

- **Cost** — Count model requests per assignment outside OpenCode and refuse the next one at the limit. The OpenShell gateway [cannot count them](../../../trials/WorkspaceIsolation/README.md#result). Try its [middleware](https://docs.nvidia.com/openshell/latest/extensibility/supervisor-middleware) first: it can refuse a request before the credential is added, and OpenShell blocks the traffic when it is down. If its interface changes too often, put a small broker in front of the provider. The [sandbox](../isolate-agent-workspaces/design.md) ends when the time is up. The adapter aborts too, but its abort is not the limit: it stops when the host stops.
- **Permissions** — One OpenCode server per assignment, in its own sandbox and with its own password. Answer a request with `once`, never with `always`. Assume that the agent can read the password and approve its own requests. So the sandbox and the gateway decide what is possible, and an approval inside OpenCode only informs.
- **Stopping** — Cancelled means that the sandbox and every process in it are verified gone. Until then show **Stopping** and start no replacement.
- **Repeats** — Create the session under the [lock of its operation](../recover-interrupted-execution/design.md#dispatch). After a crash, inspect the session before sending anything. Pause interrupted work for a person, because the same message would run it again.
- **Plan** — Keep the approved plan in an instructions file outside the workspace, so that a shortened session still has it.

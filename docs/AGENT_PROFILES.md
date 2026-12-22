# Agent profiles, tools and context

[Documentation guide](README.md) · [Column settings](WORKFLOW_CONFIGURATION.md) · [Orchestration](AGENT_ORCHESTRATION.md) · [Provider access](PROVIDER_ACCESS.md)

**Proposed for v0.1.** A profile defines who can perform an assignment. A stage defines what it needs and when it can advance. The same reviewer can serve several stages without copying its instructions or credentials.

## From the agent library to a run

In **Agent library**, create a profile, select a connection and model, choose instructions and request tools. In **Column settings**, assign the profile to a stage. Preview the actual inputs, allowed actions and denied capabilities before publishing. Editing a published profile creates a new revision. Active runs retain their resolved revision.

This illustrative configuration uses a fake runtime so the duplicate-notification fixture needs no credentials. It describes the intended contract. There is no importer yet.

```yaml
id: notification-fixer
revision: 1
runtime: fake
connectionRef: local-fixture
model: deterministic-patch
instructions: |
  Apply the approved plan in the assigned workspace.
  Return a patch and explain which replay test verifies the change.
inputs: [approved-plan]
outputs: [candidate-diff, change-summary]
tools:
  required: [workspace.read, workspace.patch]
  optional: [fixture.replay]
permissions:
  writePaths: ["src/notifications/**", "tests/notifications/**"]
  network: deny
context:
  scope: attempt
  required: [approved-plan, acceptance-criteria]
  maxInputTokens: 8000
limits:
  timeoutMinutes: 10
  maxAttempts: 2
```

The example paths and tool IDs belong to a synthetic fixture. The execution service collects the actual workspace diff. A separate check verifies the patch before the stage emits an integrated diff.

## Resolve an assignment

1. Resolve the profile revision, runtime adapter, connection reference and model. Reject unknown IDs, missing artifacts, conflicting output types and unsupported settings.
2. Intersect requested capabilities with runtime support and project, stage and worker restrictions. Use the narrowest path scope and smallest remaining budget. A required tool denied by any layer blocks dispatch. Show unavailable optional tools and continue without them.
3. Save the resolved versions, input hashes, effective tool scopes and policy revision with the attempt. Keep secrets out of the snapshot. Recheck current restrictions before each consequential operation.
4. Enforce file and network limits in the execution environment. Restrict the worker independently of the adapter's connection to a model provider. A tool name alone cannot constrain a shell or filesystem.

**Example.** If the stage permits edits only under the test directory, the profile cannot modify application code. If the approved plan requires that change, pause and identify the conflicting rule. A supervisor cannot grant the missing access.

## Context and memory

For the first demo, pass the acceptance criteria, pinned base revision and declared artifacts. Keep scratch notes private to each attempt. A restarted attempt can recover its own session. A revision gets fresh scratch space. Only explicitly selected artifacts cross that boundary.

Reserve space for required instructions and evidence first. Remove optional history before truncating a required input. If required material still exceeds the limit, pause and show what did not fit. Label estimates and reject a hard cap that the adapter cannot enforce.

**Later experiment.** Allow opt-in retrieval within a project. Record source path, revision, owner, expiry and access scope for each entry. Recheck access at retrieval, exclude deleted or expired sources, and invalidate stale summaries when the source changes. Present retrieved material as untrusted context. Keep project indexing and cross-run memory disabled by default.

## Skills and MCP extensions

This section covers tools an agent can call. For the reverse direction, see [OpenSDLC as an MCP server](MCP.md).

**After the first demo.** A skill supplies versioned instructions. An MCP server exposes tools. Neither can grant permissions.

- Register skills by ID, version and content hash. Review changes before reuse. Repository discovery can suggest a skill but cannot activate it automatically.
- Register a server with its transport, approved command or endpoint, connection reference and tool allowlist. Inspect tool names and input schemas. Require review when a tool definition changes.
- Resolve tools by server and tool ID. Run local servers under restricted accounts. Route remote calls through approved endpoints. Treat returned content as untrusted and validate it before using it as an artifact.
- If an extension disappears, reapply the required versus optional rule. Record the failure without logging credentials or raw sensitive inputs.

See OpenCode's [skills](https://opencode.ai/docs/skills/) and [MCP configuration](https://opencode.ai/docs/mcp-servers/) for adapter details. These OpenSDLC controls remain proposals.

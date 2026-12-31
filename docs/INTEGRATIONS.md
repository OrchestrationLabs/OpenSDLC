# Integrations

[Start here](README.md) · [Architecture](ARCHITECTURE.md) · [Session recovery](adr/0003-opencode-integration.md) · [Runtime adapters](adr/0004-provider-agnostic-agent-runtime.md) · [Isolation](adr/0006-workspace-isolation.md)

- **First demo** — Run only the fake. In v0.1 start with the [OpenCode capability matrix](adr/0004-provider-agnostic-agent-runtime.md#opencode-capability-matrix).
- **Later** — Let assistants inspect OpenSDLC. Separately, let workers use approved external tools.
- **Always** — Keep credentials outside profiles, workflows, prompts, logs and worker-readable files.

## GitHub

**Proposed · v0.2** — [Import issues](../openspec/changes/pull-ready-work/design.md#import) with a chosen label into the backlog, read-only. Issue text is untrusted and releases nothing. Open draft PRs only after separate approval. Recheck the integrated patch after resolving conflicts. Reconcile a lost publication response before retrying to avoid duplicate PRs.

**Proposed · v0.4** — [Start one named workflow](../openspec/changes/trigger-deployments/design.md#trigger) per environment with a credential that can do nothing else. No agent sees it.

## OpenSpec

**Future idea.** Today contributors use [OpenSpec](../CONTRIBUTING.md#openspec) to plan changes to this repository. OpenSDLC itself would remain usable without it.

- Start read-only. Link a card to a change in the connected repository. Show its proposal, scenarios and tasks on the card.
- Let a reviewer approve a specific revision. Pass that revision to agents and show test evidence against each scenario. Recheck approval when the proposal changes.
- Later, offer to draft a proposal from a card or update tasks. Require explicit permission before writing files or archiving a change.

## Provider access

- **Proposed** — Run OpenCode inside OpenShell. Register model credentials only at the gateway. Its [provider proxy](https://docs.nvidia.com/openshell/latest/how-it-works/providers/overview) replaces opaque placeholders only for approved endpoints. Keep real secrets out of profiles, prompts, environment variables, process arguments and worker-readable files. Approve only the provider's own official address, because an answer that [repeats the credential](adr/0006-workspace-isolation.md#trial-result) reaches the worker.
- **Parked idea** — Show OpenShell access requests in the review inbox. A request grants no access.

- Pin the [OpenCode API](https://opencode.ai/docs/build/api) version. Check [provider support](https://opencode.ai/docs/providers/) and current account terms before live use.
- Verify API access and spending authorization. A subscription describes billing. OAuth describes sign-in. Neither alone proves unattended use is permitted.
- Use a dedicated test identity and an opaque connection reference. Block ambiguous combinations. Shared accounts are outside v0.1.
- Pause on expiry, revocation or quota exhaustion. Keep the operation ID. Never switch silently to paid API usage.
- Label unknown usage and cost. Reject a hard cap if usage cannot be bounded and measured.

<details>
<summary>Record the access decision</summary>

| Field | Record |
| --- | --- |
| Runtime and account | Version, provider, plan, model and identity type |
| Access | Authentication method, billing arrangement and approved usage scope |
| Evidence | Documentation links, review date, reviewer and redacted test results |
| Failure behaviour | Expiry, revocation, ambiguous dispatch and quota handling |
| Decision | Supported for the stated scope, blocked, or unresolved |
| Recheck | Runtime, plan, provider policy or deployment mode changes |

- Include dated provider links and whether the operator was present. Recheck after changes. Approval to edit code never grants spending rights.

</details>

## Agent feedback

- Check the pinned OpenCode version for question events, replies, live instructions, pause and cancellation. Test each before enabling controls.
- Route by session and attempt. Persist the [conversation](../openspec/changes/human-agent-collaboration/design.md) in OpenSDLC. If live input is unavailable, show queued delivery or offer a revision. Never claim an unsupported pause succeeded.

## Agent access and memory

- Pin the profile, model, tools and connection per run. Profile edits create a new revision for future runs. Keep provider details inside the adapter. Translate events and redact diagnostics.
- Allow only tools permitted by the runtime, project, stage and agent. Apply the smallest limits and narrowest folder access.
- Enforce restrictions outside the model. Separate worker network limits from provider connections.
- Save effective permissions, policy version and input hashes. Recheck before consequential actions.
- Send only the base revision, acceptance criteria and selected outputs. Keep private notes within the same attempt.
- Resume the same session when possible. A revision starts fresh. Remove optional history first and pause if required evidence cannot fit.
- **Proposed · v0.2** — Send short [project knowledge](../openspec/changes/add-project-knowledge/design.md) that a person accepted, and record which entries each attempt received. Capture no conversation as memory.

<details>
<summary>Agent setup checks</summary>

- Validate the selected connection, model, input types and required outputs before dispatch.
- Show a conflict if an approved plan needs application edits but the project allows only test edits.
- Reserve context space for instructions and evidence first. Label token estimates. Block unenforceable hard caps.
- Keep provider diagnostics separate and redacted. Reauthorize without changing the operation ID.
- Treat an agent's suggested knowledge as untrusted until a person accepts it. Recheck scope and review date for every new run.

</details>

## MCP server

- **Proposed after the demo** — An assistant can ask “Why is PAY-42 waiting?” without changing the board.
- Start with local stdio and a read-only identity bound to one project. Check the same permissions as the UI on every request. Revocation takes effect on the next call.
- Never grant access based on a supplied ID. No direct database, runtime or credential access. Workers cannot approve their own assignments.

**Proposed · v0.2** — The [Supervisor](adr/0010-supervisor-authority.md) uses deterministic rules on scoped events. Its read-only tool surface is limited to `get_run` and `list_pending_reviews`. Use the same internal queries before public MCP ships. All proposals go to the server policy check outside MCP.

<details>
<summary>Parked ideas · Public MCP tool list</summary>

| Proposed tool | Required input | Result |
| --- | --- | --- |
| `list_cards` | `boardId` | Page of visible card IDs, titles, columns and run states. Accept optional column and cursor filters. |
| `get_card` | `cardId` | Current column, active run ID if present and card revision |
| `get_run` | `runId` | Stage, status, reason, revision and references to permitted evidence |
| `list_pending_reviews` | `boardId` | Page of review IDs, card IDs, actions and evidence revisions visible to the caller |

</details>

<details>
<summary>Example response and MCP safeguards</summary>

```json
{
  "runId": "run-42",
  "revision": 7,
  "stage": "planning",
  "status": "waiting_for_approval",
  "reason": "Plan revision 2 requires human review",
  "evidence": [{"kind": "plan", "revision": 2}]
}
```

- Check another project’s ID, a missing card, a misleading title and revoked access. Reading twice must leave approval pending. Compare the UI at the same revision.
- Fetch the card, then its run. Report that plan v2 needs a person before coding begins.
- Validate schemas and limit response sizes. Exclude raw prompts, patches, paths, logs and secrets.
- Treat titles as data. Limit page size and validate both inputs and results. Return the same result for unknown and hidden IDs. Audit caller, scope, tool and outcome.
- Later, consider separate permission for draft cards, starts and cancellation. Require the UI's policy, revision and command checks.
- No approval, publication or merge tools. Evaluate remote HTTP only with verified identity, transport security and token audience.
- See the MCP specifications for [tools](https://modelcontextprotocol.io/specification/latest/server/tools), [transport](https://modelcontextprotocol.io/specification/latest/basic/transports) and [authorization](https://modelcontextprotocol.io/specification/latest/basic/authorization).

</details>

## External tools for workers

- A [skill](https://opencode.ai/docs/skills/) supplies instructions. Review its ID, version and content hash. Discovery never enables it automatically.
- An external [MCP server](https://opencode.ai/docs/mcp-servers/) supplies tools. Register its transport, command or endpoint, connection and allowed tool IDs.
- Review schema changes. Restrict local accounts and remote endpoints. Validate results and redact failures.
- Block missing required tools. Warn on optional ones. Workers never inherit the developer's MCP access.

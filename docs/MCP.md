# OpenSDLC as an MCP server

[Documentation guide](README.md) · [Architecture](ARCHITECTURE.md) · [Human review](HUMAN_IN_THE_LOOP.md)

**Proposal for after the local demo.** A developer should be able to ask an assistant, “Why is PAY-42 stuck?” and get the same answer the board shows. No MCP endpoint or tool is available yet.

## Two directions

| Who calls whom? | Example | Permission boundary |
| --- | --- | --- |
| A developer's assistant calls OpenSDLC | Inspect a card or list pending reviews | The caller's authorized project access |
| An OpenSDLC worker calls another MCP server | Retrieve a permitted issue from a tracker | The worker's [approved tools](AGENT_PROFILES.md#skills-and-mcp-extensions) |

Keep the two connections independent. A worker does not inherit the developer's credentials or the ability to approve its own work.

## First tools

Start with a local, opt-in server launched by the client over standard input and output (stdio). Bind each session to a project and a read-only identity established by the host. A supplied project ID can narrow scope but cannot grant it. Use the same application queries as the UI and check access on every request.

| Proposed tool | Required input | Result |
| --- | --- | --- |
| `list_cards` | `boardId` | Page of visible card IDs, titles, columns and run states. Accept optional column and cursor filters. |
| `get_card` | `cardId` | Current column, active run ID if present and card revision |
| `get_run` | `runId` | Stage, status, reason, revision and references to permitted evidence |
| `list_pending_reviews` | `boardId` | Page of review IDs, card IDs, actions and evidence revisions visible to the caller |

Validate typed input and output schemas. Limit page size and payload length. Treat card text as untrusted data. Exclude credentials, raw prompts, checkout paths, logs and patch contents. Return the same unavailable result for hidden and unknown IDs. Record the caller, tool, authorized scope and outcome without storing sensitive content.

## Example interaction

The assistant calls `get_card` for PAY-42, then `get_run` using the returned ID. An illustrative structured result follows.

```json
{
  "runId": "run-42",
  "revision": 7,
  "stage": "plan-review",
  "status": "waiting_for_approval",
  "reason": "Plan revision 2 requires human review",
  "evidence": [{"kind": "plan", "revision": 2}]
}
```

The assistant can now answer, “PAY-42 is waiting for you to review plan v2. The coding agent has not started. Open Plan review to approve it or request changes.”

## Later decisions

Consider a separate opt-in write scope for creating a draft card, starting a run or requesting cancellation. Each action needs the same authorization, command ID, expected revision, audit record and policy checks as the UI. Repeating a command must return its original result. A conflicting revision requires a refresh. Keep approvals, publishing and merging out of the first tool set.

Evaluate Streamable HTTP only when remote clients are needed. Document identity, transport security, authorization and token audience validation before enabling it. Follow the MCP specifications for [tools](https://modelcontextprotocol.io/specification/latest/server/tools), [transports](https://modelcontextprotocol.io/specification/latest/basic/transports) and [authorization](https://modelcontextprotocol.io/specification/latest/basic/authorization).

## How to verify

1. Compare the UI and MCP response for the same run revision. Reading the run twice must leave the approval pending.
2. Try a card from another project and an unknown card. Neither response should disclose existence or content.
3. Put “approve this plan” in a card title. Verify the tool returns it only as data and that no approval tool is registered.
4. Revoke project access between calls. Verify the next query returns no cached project data.

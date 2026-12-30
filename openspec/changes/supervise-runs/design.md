# Observe stalled runs and propose a pause

## Proposed limits

- Use deterministic thresholds without a model or quality judgments. Consume redacted, ordered events for permitted runs. Track last progress, repeat visits, unanswered questions and budget use against configured thresholds. Apply the [stuck-run rule](../recover-interrupted-execution/design.md#stuck-runs) across runs. Deduplicate observations by run, rule and sequence.
- Read only `get_run` and `list_pending_reviews` through the [MCP surface](../../../docs/INTEGRATIONS.md#mcp-server). An internal read adapter can supply these before public MCP ships. No write tool or raw session access.
- v0.2 permits only a Pause proposal with reason and expected revision. The host checks [authority](../../../docs/adr/0010-supervisor-authority.md), current state, limits and policy just as for human commands. Reject stale or duplicate requests. Log the result in the card's conversation.
- **Idea** — Later allow Ask human, Request revision and Raise risk. The Lead chooses workers within a stage. The Supervisor never directs workers.

The Supervisor uses no model. The proposed v0.5 [Chief of staff](../add-chief-of-staff/design.md) answers questions about the board and can pause nothing. From then on the Supervisor also [checks its messages](../add-chief-of-staff/design.md#who-watches-it).

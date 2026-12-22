# Recovery experiment

## Context

Test [workflow recovery](../../../docs/adr/0002-workflow-orchestration.md) and [approval scope](../../../docs/adr/0005-human-in-the-loop.md) together. Both ADRs remain proposed.

## Decisions

- Save the Elsa wait and pinned workflow before showing the review.
- Recheck permissions and evidence. In one PostgreSQL transaction, consume the pending review once and queue a resume request.
- Reuse the operation ID on redelivery. Deduplicate at the consumer so a crash after delivery cannot start a second fake assignment.

## Risks

A fake cannot prove that a remote edit ran only once. Test [OpenCode recovery](../../../docs/adr/0003-opencode-integration.md) separately.

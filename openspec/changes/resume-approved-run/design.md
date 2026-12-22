# Recovery experiment

## Context

Test [workflow recovery](../../../docs/adr/0002-workflow-orchestration.md) and [approval scope](../../../docs/adr/0005-human-in-the-loop.md) together. Both ADRs remain proposed.

## Decisions

- Save the Elsa wait and pinned workflow before showing the review.
- Recheck permissions and evidence. In one PostgreSQL transaction, consume the pending review once and queue a resume request.
- Reuse the operation ID on redelivery. Deduplicate at the consumer so a crash after delivery cannot start a second fake assignment.

## Risks

A fake cannot prove that a remote edit ran only once. Test [OpenCode recovery](../../../docs/adr/0003-opencode-integration.md) separately.

## Workflow versions and approval

- Check profiles, inputs, outputs, checks and destinations before publishing. Reject missing or ambiguous choices.
- Compile a linear route into Elsa activities. OpenSDLC owns routing and permissions. Later validate group boundaries, reachable steps, matching splits and joins, conditions and bounded loops.
- New runs use the latest publication. Preserve column IDs, routes, steps, profile and template versions, rules and limits for active runs. Drafts have no effect.
- Apply stricter permissions on resume. Block missing inputs. A revised plan invalidates affected results.
- Save the wait before showing **Approve**. Match the reviewer, action, run, attempt, base commit, evidence hashes and policy revision.
- Save the decision and pending resume command in one transaction. Check whether Elsa already resumed. Recheck permissions, files and tests against the actual changes.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/approval.dark.png">
  <img alt="Review sequence showing a durable wait, one approval and a local diff." src="../../../docs/assets/diagrams/approval.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/approval.mmd)

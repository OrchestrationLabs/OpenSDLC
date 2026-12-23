# Recovery experiment

## Context

Test [workflow recovery](../../../docs/adr/0002-workflow-orchestration.md) and [approval scope](../../../docs/adr/0005-human-in-the-loop.md) together. Both ADRs remain proposed.

## Decisions

- Persist the Execution wait and pinned workflow before showing the review. Compare plain PostgreSQL with an Elsa wait and timer adapter.
- Recheck permissions and evidence. In one PostgreSQL transaction, consume the pending review once and queue a resume request.
- Reuse the operation ID on redelivery. Deduplicate at the consumer so a crash after delivery cannot start a second fake assignment.

## Risks

A fake cannot prove that a remote edit ran only once. Test [OpenCode recovery](../../../docs/adr/0003-opencode-integration.md) separately.

## Workflow versions and approval

- Check profiles, inputs, outputs, checks and destinations before publishing. Reject missing or ambiguous choices.
- Run a linear route from Execution records. OpenSDLC owns routing and permissions. Later validate group boundaries, reachable steps, matching splits and joins, conditions and bounded loops.
- New runs use the latest publication. Preserve column IDs, routes, steps, profile and template versions, rules and limits for active runs. Drafts have no effect.
- Apply stricter permissions on resume. Block missing inputs. A revised plan invalidates affected results.
- Save the wait before showing **Approve**. Match the reviewer, action, run, attempt, base commit, evidence hashes and policy revision.
- Save the decision and pending resume command in one transaction. Use a unique wait key so a duplicate wakeup cannot advance a run. Recheck permissions, files and tests against the actual changes.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/approval.dark.png">
  <img alt="Review sequence showing a durable wait, one approval and a local diff." src="../../../docs/assets/diagrams/approval.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/approval.mmd)

## Two developer-days

Run the same suite against plain PostgreSQL and the Elsa adapter. Execution owns run, stage run and wait rows. Use one conditional wait update and one unique outbox insert in the same transaction as the decision. Deliver after commit. Adapter notifications can repeat. Never depend on a distributed transaction or an Elsa query to reconstruct progress.

Compare setup effort, upgrade recovery and code needed to reconcile both stores. Use [ADR 0002](../../../docs/adr/0002-workflow-orchestration.md) to decide. If the fallback fails too, block release until it passes.

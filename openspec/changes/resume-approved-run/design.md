# Recovery experiment

## Context

Test [workflow recovery](../../../docs/adr/0002-workflow-orchestration.md) and [approval scope](../../../docs/adr/0005-human-in-the-loop.md) together. Both ADRs remain proposed.

## Decisions

- Build the route from validated columns at runtime. The engine owns progress, waits and cancellation. OpenSDLC stores policy decisions and projects ordered engine events. Rebuild the board from those events without dispatching work.
- Persist the engine wait before exposing a question or approval. Claim a matching review once by wait ID and revision. Record the decision and delivery intent atomically.
- Deliver after commit using [engine-specific dispatch](../recover-interrupted-execution/design.md#dispatch). On redelivery the engine consumes each wait key once. Reconcile missing acknowledgements against engine history. Never advance on a projection write.

## Risks

A fake cannot prove that a remote edit ran only once. Test [OpenCode recovery](../../../docs/adr/0003-opencode-integration.md) separately.

## Workflow versions and approval

- Check profiles, inputs, outputs, checks and destinations before publishing. Reject missing or ambiguous choices.
- Start with linear routes in the selected engine. Later validate group boundaries, reachable steps, matching splits and joins, conditions and bounded loops.
- New runs use the latest publication. Preserve column IDs, routes, steps, profile and template versions, rules and limits for active runs. Drafts have no effect.
- Apply stricter permissions on resume. Block missing inputs. A revised plan invalidates affected results.
- Save the wait before showing **Approve**. Match the reviewer, action, run, attempt, base commit, evidence hashes and policy revision.
- Save the decision and pending resume command in one transaction. Use a unique wait key so a duplicate wakeup cannot advance a run. Recheck permissions, files and tests against the actual changes.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/approval.dark.png">
  <img alt="Review sequence showing a durable wait, one approval and a local diff." src="../../../docs/assets/diagrams/approval.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/approval.mmd)

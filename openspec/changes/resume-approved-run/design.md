# Recovery experiment

## Context

Test [workflow recovery](../../../docs/adr/0002-workflow-orchestration.md) and [approval scope](../../../docs/adr/0005-human-in-the-loop.md) together. Both ADRs remain proposed.

## Decisions

- Build the route from validated columns at runtime. The run saga owns progress, waits and cancellation. OpenSDLC stores policy decisions and projects ordered run events. Rebuild the board from those events without dispatching work.
- Persist the wait before exposing a question or approval. Claim a matching review once by wait ID and revision. Record the decision and delivery intent atomically.
- Deliver after commit using [durable dispatch](../recover-interrupted-execution/design.md#dispatch). On redelivery the saga consumes each wait key once. Reconcile missing acknowledgements against the run's events. Never advance on a projection write.

## Run saga

- One saga class serves every workflow. It reads the pinned version and holds the current stage, attempt IDs and pending assignments. Add no saga class per workflow, no workflow language and no replay.
- Every wait schedules a timeout message unless it is an [open human wait](../recover-interrupted-execution/design.md#stuck-runs).
- Every command, reply and timeout carries the stage attempt ID. Ignore a message whose attempt ID is not current and record why.
- Handle a message for a finished run without throwing.
- v0.1 routes stay linear with one agent per stage. The trial completes two fake assignments together only to prove the v0.2 join.
- Retry on a saga concurrency conflict. The [trial](../../../trials/WorkflowRuntime/README.md#what-it-showed) showed that retries run out when many agents of one stage finish together. Handle each run's messages in order before a stage may have more than one agent.
- On Resume, [inspect the previous attempt](../recover-interrupted-execution/design.md#dispatch) of each unfinished agent before replacing it, because it may still be working. Before a stage may have more than one agent, keep the accepted results and start only the agents without one. Start all of them again only when their inputs changed.
- Accept a result only from an agent that the current attempt assigned.
- Set retry policies per exception type. Turn on fault events so a dead-lettered message pauses its run with the reason shown.
- Store run events with Marten or with EF Core saga storage and an events table. A [comparison after acceptance](tasks.md#after-acceptance) decides which.

## Risks

A fake cannot prove that a remote edit ran only once. Test [OpenCode recovery](../../../docs/adr/0003-opencode-integration.md) separately.

## Workflow versions and approval

- Check profiles, inputs, outputs, checks and destinations before publishing. Reject missing or ambiguous choices.
- Start with linear routes in the run saga. Later validate group boundaries, reachable steps, matching splits and joins, conditions and bounded loops.
- New runs use the latest publication. Preserve column IDs, routes, steps, profile and template versions, rules and limits for active runs. Drafts have no effect.
- Apply stricter permissions on resume. Block missing inputs. A revised plan invalidates affected results.
- Save the wait before showing **Approve**. Match the reviewer, action, run, attempt, base commit, evidence hashes and policy revision.
- Save the decision and pending resume command in one transaction. Use a unique wait key so a duplicate wakeup cannot advance a run. Recheck permissions, files and tests against the actual changes.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/approval.dark.png">
  <img alt="Review sequence showing a durable wait, one approval and a local diff." src="../../../docs/assets/diagrams/approval.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/approval.mmd)

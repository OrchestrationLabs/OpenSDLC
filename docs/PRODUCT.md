# OpenSDLC product requirements

[Documentation guide](README.md) · **Decision draft · v0.1 through v1.0** · [Overview](../README.md) · [Delivery plan](ROADMAP.md)

## Who is this for?

A developer wants to delegate a well-defined change, see what the agent did and leave the process unattended between decisions. The first release serves one local operator working on one trusted test repository. Future team workflows add authenticated reviewers, scoped permissions and shared history.

**First useful outcome.** Take a card from an acceptance criterion to a tested local diff. Pause for a decision, restart the application and finish without repeating a completed action. The operator publishes nothing in v0.1.

## The board

A project owns repositories, boards and reusable agent profiles. A work item holds the requested outcome, acceptance criteria, base revision and linked runs. A column displays one or more stages. The simplest board has one stage per column.

| Surface | User action | Observable result |
|---|---|---|
| Board | Drag a ready card to the next permitted column | A pending move becomes confirmed only after the server accepts it. Invalid moves snap back with a reason. |
| Column settings | Edit name, order, agent assignments, gates and exit rules | Save a draft. Publishing creates a new immutable workflow version. |
| [Agent library](AGENT_PROFILES.md) | Choose provider, model, instructions, tools and output format | The editor shows the effective permissions and unresolved configuration. |
| Run detail | Inspect timeline, logs, artifacts and current diff | Each output identifies its producer, revision and attempt. A refresh restores the view. |
| Approval inbox | Inspect evidence, approve, reject or request changes | The recorded decision identifies the reviewer and the exact change reviewed. |
| Workflow designer | Connect stages, conditions, parallel branches and joins | Validation reports unreachable stages, ambiguous routes and unbounded loops before publication. |
| History | Compare completed, cancelled and failed runs | Show elapsed time, retries, interventions and reported usage. Unknown costs stay unknown. |

The first five surfaces can be panels on one screen. Graph editing and historical comparisons come later. Reordering columns changes presentation only. The linear editor provides an explicit execution order and previews the resulting route before publishing.

## Walkthrough

PAY-42 is the card waiting for a decision on the [example board](../README.md). Here is the full path for that one card.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/overview.dark.png">
  <img alt="Reproduce the duplicate notification, review the plan, implement the fix and check the replay test." src="assets/diagrams/overview.png">
</picture>

[Mermaid source](assets/diagrams/overview.mmd)

If the developer closes the app during review, the same plan should be waiting after restart. Approving it twice should still produce one implementation attempt.

1. Add a card with the criterion “Deliver the same event twice and observe one notification.” Choose a fixture repository and capture its base commit.
2. Start research. An agent with read-only access produces a plan identifying the handler and the proposed regression test.
3. Review the plan. Requesting changes stores a reason and produces a new revision. Approval applies only to the selected revision.
4. An implementation agent receives the accepted plan and writes to a disposable workspace. It cannot publish a branch or change its own permissions.
5. The runner executes a fixed test command. On failure, retain the log and diff. The operator may retry within budget, revise the plan or cancel.
6. Review the successful diff locally. A later GitHub integration can open a draft PR after a separate approval. Merge remains a human action.

## Configuring a workflow

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/feature.dark.png">
  <img alt="Feature workflow from research and planning through policy review, parallel implementation, tests and draft PR review." src="assets/diagrams/feature.png">
</picture>

[Mermaid source](assets/diagrams/feature.mmd)

This is the full feature template. An issue fix can omit research and competitor analysis. A documentation task may use a single writer followed by a link check. Every template is editable. Security checks operate only on authorized code and test fixtures.

### Stage settings

See [column configuration](WORKFLOW_CONFIGURATION.md), [agent coordination](AGENT_ORCHESTRATION.md) and [review rules](HUMAN_IN_THE_LOOP.md) for the proposed behaviour.

- **Inputs and outputs.** Bind named artifacts from earlier stages. A missing required input blocks execution. A revised plan marks dependent results stale.
- **Assignments.** Choose zero agents for a deterministic check or manual review. v0.1 permits one agent per agent stage. Later stages support ordered lists, isolated parallel runs, conditional selection, supervisor delegation and consensus with explicit disagreement handling.
- **Limits.** Set time, attempts, concurrency and usage budgets. A more restrictive project policy wins. Display remaining attempts and the reason for a pause.
- **Transitions.** Select a destination for success, failure and blocked work. Each automatic return edge must consume a finite retry allowance. Exhaustion pauses for inspection.

Example design for a future multi-agent column. Names are illustrative and do not yet define an import format.

```yaml
stage: implementation
inputs: [approved-plan]
agents: [backend, frontend]
mode: parallel
join: all
workspace: isolated-per-agent
limits:
  maxConcurrent: 2
  timeoutMinutes: 30
  maxAttempts: 2
approval:
  mode: conditional
  reviewAt: high
outputs: [integrated-diff]
routes:
  success: testing
  failure: inspect
  blocked: review
```

## Human decisions

A gate evaluates the requested action before execution and the proposed result before any higher-impact next step. A low-risk initial plan cannot authorize a later sensitive diff.

| Mode | Behaviour |
|---|---|
| Automatic | Continue when mandatory checks and project policy allow it. |
| Always review | Wait for an explicit decision on every entry. |
| Conditional | Continue below the configured threshold if checks pass and evidence is complete. |
| Manual | Wait for a person to perform the step and supply the required output. |

**Default when unspecified.** Use conditional review at high risk. Low-risk documentation may proceed after validation. Medium-risk business logic requires passing checks. Authentication, schema changes and critical actions require explicit review. Unknown risk or incomplete evidence pauses. A forbidden action stays blocked even with approval. Publishing, merging and production access are disabled in v0.1.

The reviewer sees the requested action, affected files, risk reasons, diff, test evidence and remaining budget. Approval resumes once. Rejection ends the run. Requesting changes invalidates approval and starts a bounded revision. Editing an artifact creates a new revision. Reassignment creates a new attempt. Cancellation stops scheduling and preserves evidence.

## What success looks like

Follow the [evaluation protocol](EVALUATION.md) for comparable runs. For each fixture, record time to reviewed diff, intervention count, first-pass test result and duplicate external effects. Compare equivalent tasks against a manual baseline. A fast run with failing acceptance tests does not count as a success. The initial release gate requires zero duplicate writes in the recovery scenarios in the [roadmap](ROADMAP.md).

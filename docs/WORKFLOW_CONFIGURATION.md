# Configuring a Kanban column

[Documentation guide](README.md) · [Product](PRODUCT.md) · [Agent execution](AGENT_ORCHESTRATION.md) · [Human review](HUMAN_IN_THE_LOOP.md)

**Design proposal.** Start with one visible column per stage. A column can later group several stages into a subworkflow. The board and graph editor share one versioned workflow definition.

## What the operator edits

Open **Implementation → Settings**. The first screen shows the stage name, assigned profiles and the next destination. Advanced controls appear as needed.

| Control | Behaviour |
| --- | --- |
| General | Rename, recolour or reorder a column without changing its stable ID. A change to execution order requires a route edit. |
| Stages | Start with one stage. When grouped, choose an entry stage and connect internal steps. Show the current step on the card. |
| Agents | Pick reusable [agent profiles](AGENT_PROFILES.md), inspect allowed tools and choose an execution strategy. Supervisor mode reveals a separate supervisor selector and worker pool. |
| Inputs and outputs | Bind each required input to a named output and schema. Preview what each assignment can read. |
| Review | Show inherited project rules, local conditions and a preview of the effective decision. |
| Limits | Display the effective deadline, concurrency, attempt count and optional spend cap. |
| Routes | Select success, failure and blocked destinations. Preview the actual path before publishing. |

Adding a column creates a draft. Duplicating one generates fresh IDs and leaves external bindings for confirmation. Removing a referenced stage requires repairing inbound routes and dependent inputs before publication. Keep the prior board projection for active runs.

## A supervised implementation column

Illustrative future configuration. This fragment references existing stages and profiles. It is not an implemented import format. The operator chooses a single column and sees two internal steps.

```yaml
column:
  id: build
  name: Implementation
  entry: implement
  stages: [implement, verify]
stages:
  - stage: implement
    inputs: [approved-plan]
    mode: supervisor
    supervisor: tech-lead
    agents: [backend, frontend]
    join: all-assigned
    workspace: isolated-per-agent
    limits:
      maxConcurrent: 2
      maxIterations: 3
      maxAttempts: 2
      timeoutMinutes: 30
      maxCostUsd: 10
    approval:
      mode: conditional
      reviewAt: high
    outputs: [integrated-diff]
    routes: {success: verify, failure: inspect, blocked: review}
  - stage: verify
    mode: check
    check: replay-notification
    inputs: [integrated-diff]
    outputs: [test-report]
    routes: {success: testing, failure: inspect, blocked: review}
```

The implementation stage passes a candidate diff to a registered deterministic check. The card stays in Implementation until verification passes. The next column can run broader tests. A blocked route exposes the suspended work to a reviewer. It never grants permission to skip the blocked step.

## Publication checks

1. Resolve IDs, profile versions, registered checks, artifact schemas and destinations. Reject missing or ambiguous bindings.
2. Require one entry into each group, reachable stages and an explicit exit. Reject cycles that can run without consuming a finite allowance.
3. Enforce [strategy constraints](AGENT_ORCHESTRATION.md). Reject unsupported features for the selected runtime, including unenforceable hard limits.
4. Save an immutable snapshot. Pin referenced profile and template versions. New runs use the new version. Existing runs keep their original definition, subject to tighter current policy.

Dragging a card requests a transition. The server checks its current revision, required evidence and permissions. If denied, restore the card and explain what is missing. Keyboard moves follow the same path.

## Delivery sequence

Follow the [roadmap](ROADMAP.md). v0.1 targets a linear board with editable columns and a single agent per automated agent stage. v0.2 adds sequential and parallel work. The visual designer follows in v0.3. Grouped stages, conditional assignment and supervisor mode remain proposals.

**Acceptance example.** Start a card on version 3, then rename Implementation and replace its worker in version 4. After restart the old card retains the original assignment. A new card uses the replacement. Neither card can skip verification through drag and drop.

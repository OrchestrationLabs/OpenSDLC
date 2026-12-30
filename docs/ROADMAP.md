# Roadmap

[Start here](README.md) · [OpenSpec backlog](README.md#proposals)

## Phase 0

**Built · First demo.** It joins the [local app](../openspec/changes/bootstrap-local-stack/tasks.md) and [fake agent](../openspec/specs/offline-agent/spec.md). One card moves through two columns, Planning and Implementation. The [walkthrough](../openspec/changes/review-local-change/tasks.md) is recorded. Two setup checks are open: a [second developer's start](../openspec/changes/bootstrap-local-stack/tasks.md#local-startup) and a pull request that fails CI on purpose.

**Order** — Build the [API](../openspec/changes/bootstrap-local-stack/tasks.md#api) and [UI](../openspec/changes/bootstrap-local-stack/tasks.md#ui) in parallel. Add [local startup and CI](../openspec/changes/bootstrap-local-stack/tasks.md#local-startup). Once the API exists, add the fake agent and the stage thread. Finish with the walkthrough.

**Exit** — In the [stage thread](../openspec/changes/human-agent-collaboration/tasks.md), read a plan and question, answer it, approve the revision separately and see a simulated patch. Discard the hard-coded two-stage script after the demo. No workflow runtime, OpenCode or sandbox.

## v0.1

**Proposed · Start three experiments in parallel.** Record evidence and accept or reject each ADR after review. The [run saga trial](../trials/WorkflowRuntime/README.md) passed its six gates and awaits independent reproduction.

| Experiment | Decision |
| --- | --- |
| [OpenCode capabilities](../openspec/changes/integrate-opencode-runtime/tasks.md) | [ADR 0004](adr/0004-provider-agnostic-agent-runtime.md) |
| [Wolverine run saga, Temporal if needed](../openspec/changes/resume-approved-run/tasks.md) | [ADR 0002](adr/0002-workflow-orchestration.md) |
| [OpenShell isolation](../openspec/changes/isolate-agent-workspaces/tasks.md) | [ADR 0006](adr/0006-workspace-isolation.md) |

**Order** — Each step lists changes, not tasks.

1. Run the three experiments in parallel with [operator authentication](../openspec/changes/authenticate-local-operator/tasks.md).
2. After isolation passes, add [checks and artifacts](../openspec/changes/define-checks-and-artifacts/tasks.md) and the [OpenCode adapter](../openspec/changes/integrate-opencode-runtime/tasks.md). Start no live agent from the app before operator authentication works.
3. After the run saga passes, add [board projection](../openspec/changes/project-board-from-runs/tasks.md) and [result reuse](../openspec/changes/reuse-stage-results/tasks.md).
4. After checks and authentication, add [risk rules](../openspec/changes/classify-risk/tasks.md).
5. After waits and OpenCode pass, add [interrupted-work recovery](../openspec/changes/recover-interrupted-execution/tasks.md).
6. Close with the [local review](../openspec/changes/review-local-change/tasks.md) and its v0.1 thread controls.

If an experiment is rejected, revise its ADR before starting dependent work.

**Exit** — One authenticated local operator downloads a tested patch and its base commit with [risk checks](../openspec/changes/classify-risk/design.md) and [safe recovery](../openspec/changes/recover-interrupted-execution/tasks.md). No remote publishing.

## Later milestones

| Milestone | Proposed direction |
| --- | --- |
| v0.2 · Multi-agent execution | [Deterministic Supervisor](../openspec/changes/supervise-runs/proposal.md), sequential and parallel assignments, typed handoffs, bounded corrections, conflict resolution and separately approved draft PRs. |
| v0.3 · Workflow designer | Graph editing, conditions, history, version comparison and templates for bugs, features, documentation and regulated reviews. |
| v0.4 · Integrations | Import GitHub issues and extend PR handling. Explore [read-only MCP](INTEGRATIONS.md#mcp-server) and optional [native OpenSpec](INTEGRATIONS.md#openspec). |
| v0.5 · Advanced orchestration | In-stage Lead delegation, voting, custom activities, skills, external tools and project memory. |
| v1.0 · Stable release | Reproducible self-hosting, provider switching, explainable approvals, upgrades, migration, retention and restore drills. |

**Parked ideas** include opt-in browser notifications for inbox items, a [model-based Supervisor](../openspec/changes/supervise-runs/design.md), [inline comments, forms, mentions and feedback routing](../openspec/changes/human-agent-collaboration/design.md#later-options), plus [configurable re-entry, selective reruns and branching](../openspec/changes/project-board-from-runs/design.md#later-column-settings).

<details>
<summary>Early technical dependencies</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/roadmap.dark.png">
  <img alt="The fake walkthrough precedes three parallel experiments and the first tested local change." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

</details>

# Roadmap

[Start here](README.md) · [OpenSpec backlog](README.md#proposals)

## Phase 0

**Built · First demo.** It joins the [local app](../openspec/changes/bootstrap-local-stack/tasks.md) and [fake agent](../openspec/specs/offline-agent/spec.md). One card moves through two columns, Planning and Implementation. The [walkthrough](../openspec/changes/review-local-change/tasks.md) is recorded. Two setup checks are open: a [second developer's start](../openspec/changes/bootstrap-local-stack/tasks.md#local-startup) and a pull request that fails CI on purpose.

**Order** — Build the [API](../openspec/changes/bootstrap-local-stack/tasks.md#api) and [UI](../openspec/changes/bootstrap-local-stack/tasks.md#ui) in parallel. Add [local startup and CI](../openspec/changes/bootstrap-local-stack/tasks.md#local-startup). Once the API exists, add the fake agent and the conversation. Finish with the walkthrough.

**Exit** — In the [conversation](../openspec/changes/human-agent-collaboration/tasks.md), read a plan and question, answer it, approve the revision separately and see a simulated patch. Discard the hard-coded two-stage script after the demo. No workflow runtime, OpenCode or sandbox.

## v0.1

**Proposed · Start three experiments in parallel.** Record evidence and accept or reject each ADR after review. The [run saga trial](../trials/WorkflowRuntime/README.md) passed its six gates and awaits independent reproduction. The [OpenShell trial](../trials/WorkspaceIsolation/README.md) passed on Linux, but OpenSDLC must add its own limits before a live agent runs.

| Experiment | Decision |
| --- | --- |
| [OpenCode capabilities](../openspec/changes/integrate-opencode-runtime/tasks.md) | [ADR 0004](adr/0004-provider-agnostic-agent-runtime.md) |
| [Wolverine run saga, Temporal if needed](../openspec/changes/resume-approved-run/tasks.md) | [ADR 0002](adr/0002-workflow-orchestration.md) |
| [OpenShell isolation](../openspec/changes/isolate-agent-workspaces/tasks.md) | [ADR 0006](adr/0006-workspace-isolation.md) |

**Order** — Each step lists changes, not tasks.

1. Run the three experiments in parallel with [operator authentication](../openspec/changes/authenticate-local-operator/tasks.md).
2. After isolation passes, add [checks and artifacts](../openspec/changes/define-checks-and-artifacts/tasks.md) and the [OpenCode adapter](../openspec/changes/integrate-opencode-runtime/tasks.md). Start no live agent from the app before operator authentication works.
3. After the run saga passes, add [board projection](../openspec/changes/project-board-from-runs/tasks.md), the [backlog](../openspec/changes/add-backlog/tasks.md) and [result reuse](../openspec/changes/reuse-stage-results/tasks.md).
4. After checks and authentication, add [risk rules](../openspec/changes/classify-risk/tasks.md).
5. After waits and OpenCode pass, add [interrupted-work recovery](../openspec/changes/recover-interrupted-execution/tasks.md).
6. Close with the [local review](../openspec/changes/review-local-change/tasks.md) and the [conversation of the card](../openspec/changes/human-agent-collaboration/tasks.md).

If an experiment is rejected, revise its ADR before starting dependent work.

**Exit** — One authenticated local operator starts a card from the backlog and downloads a tested patch and its base commit with [risk checks](../openspec/changes/classify-risk/design.md) and [safe recovery](../openspec/changes/recover-interrupted-execution/tasks.md). No remote publishing.

## Later milestones

| Milestone | Proposed direction |
| --- | --- |
| v0.2 · Software factory | [Links between cards](../openspec/changes/link-cards/proposal.md), then [automatic pull, GitHub issue import and triage](../openspec/changes/pull-ready-work/proposal.md). [Project knowledge](../openspec/changes/add-project-knowledge/proposal.md), [settings](../openspec/changes/add-settings/proposal.md), [deterministic Supervisor](../openspec/changes/supervise-runs/proposal.md), sequential and parallel assignments, typed handoffs, bounded corrections, conflict resolution and separately approved draft PRs. |
| v0.3 · Workflow designer | Graph editing, conditions, history, version comparison and templates for bugs, features, documentation and regulated reviews. |
| v0.4 · Integrations | Show progress on GitHub issues and extend PR handling. [Trigger a deployment](../openspec/changes/trigger-deployments/proposal.md) for low-risk changes, off by default. Explore [read-only MCP](INTEGRATIONS.md#mcp-server) and optional [native OpenSpec](INTEGRATIONS.md#openspec). |
| v0.5 · Advanced orchestration | [Chief of staff](../openspec/changes/add-chief-of-staff/proposal.md) for the board, in-stage Lead delegation, voting, custom activities, skills and external tools. |
| v1.0 · Stable release | Reproducible self-hosting, provider switching, explainable approvals, upgrades, migration, retention and restore drills. |

**Known gaps** — Wanted, but not designed yet. Write a proposal before building one.

| Gap | Milestone | Why |
| --- | --- | --- |
| Alerts outside the app when a card needs a person | v0.2 | An unattended board waits until someone looks. Off by default. Send only the card's name and a link. |
| Test agents again when a model, prompt or profile changes | v0.2 | We can [compare runs](ARCHITECTURE.md#evaluation), but nothing stops a worse version. Run a fixed set of cards before publishing it. |
| Turn a production incident into a card | v0.4 | A failure after a [deployment](../openspec/changes/trigger-deployments/design.md#afterwards) should return as work and as a [risk miss](../openspec/changes/classify-risk/design.md#trust-the-rules). It arrives as New. |
| One change across several repositories | After v0.4 | A card has one repository. |

**Parked ideas** include [inline comments, forms, mentions and feedback routing](../openspec/changes/human-agent-collaboration/design.md#later-options), plus [configurable re-entry, selective reruns and branching](../openspec/changes/project-board-from-runs/design.md#later-column-settings).

<details>
<summary>Early technical dependencies</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/roadmap.dark.png">
  <img alt="The fake walkthrough precedes three parallel experiments and the first tested local change." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

</details>

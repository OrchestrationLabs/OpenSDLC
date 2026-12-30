# OpenSDLC in one minute

[Project overview](../README.md) · [Coding instructions](../AGENTS.md)

- **Goal** — Run a software factory on one board. Agents work through a backlog. People release the work, check results and decide when to intervene.
- **Status** — Early development. No release yet.
- **Built** — [API, UI, database and CI](../src/backend/README.md#run-everything), and the [two-column demo](../src/backend/README.md#runs) with an [offline agent](../src/backend/README.md#offline-agent).
- **Build next** — The three [v0.1 experiments](ROADMAP.md#v01).
- **v0.1 goal** — A tested local patch. No push, pull request, merge or production access in v0.1.

**Proposed** means a design awaiting evidence. **Idea** means parked for later. None implies shipped code.

## Why OpenSDLC?

[Aixle Flow](https://github.com/AixleHQ/flow), [Fusion](https://github.com/Runfusion/Fusion) and [Kandev](https://github.com/kdlbs/kandev) also run coding agents from a board. OpenSDLC aims for the same basics in a small tool that one person runs. Each column defines the work, the required evidence and the approval rules. The stage thread shows why a card advanced or stopped.

It is a board, not a waterfall. The stages apply to one small card at a time, and many cards move independently. From v0.2 agents pull ready cards within a [work limit](../openspec/changes/pull-ready-work/design.md#pull), as in Kanban.

SDLC means software development life cycle. The scope is code changes from request to review, including optional draft PRs. From v0.4 OpenSDLC can also [start your own pipeline](../openspec/changes/trigger-deployments/proposal.md) for a merged change. It never holds production access.

One person runs an installation. User accounts, roles and teams are [out of scope](adr/0012-local-operator.md).

## Read only what you need

| Question | Open |
| --- | --- |
| What does the developer click? | [Product](PRODUCT.md) |
| How do we implement it and why? | [Architecture and decisions](ARCHITECTURE.md) |
| How do OpenCode, model accounts and MCP connect? | [Integrations](INTEGRATIONS.md) |
| What do we build next and how do we test it? | [Roadmap](ROADMAP.md) · [Proposals](#proposals) |

## Quick links

- **Board** — [PAY-42 walkthrough](PRODUCT.md#walkthrough) · [Agent library](PRODUCT.md#create-an-agent) · [Columns](PRODUCT.md#configure-a-column) · [Multiple agents](PRODUCT.md#more-than-one-agent) · [Approvals](PRODUCT.md#human-review)
- **Backend** — [ADR index](adr/README.md) · [Workflow rules](ARCHITECTURE.md#workflow-rules) · [Module layout](ARCHITECTURE.md#module-layout) · [Recovery](ARCHITECTURE.md#approval-and-recovery) · [Internal examples](ARCHITECTURE.md#developer-examples)
- **Connections** — [Accounts](INTEGRATIONS.md#provider-access) · [Agent access](INTEGRATIONS.md#agent-access-and-memory) · [MCP server](INTEGRATIONS.md#mcp-server) · [Worker tools](INTEGRATIONS.md#external-tools-for-workers)
- **Verification** — [First tasks](ROADMAP.md#phase-0) · [Scenarios and tasks](#proposals) · [Evaluation](ARCHITECTURE.md#evaluation)

## Proposals

Use OpenSpec as the internal backlog. Each proposal links to its design, scenarios and tasks. A ticked task is built. Everything else below is planned.

| Milestone | Change |
| --- | --- |
| Phase 0 | [Start the local stack](../openspec/changes/bootstrap-local-stack/proposal.md) · [API, UI, Aspire and CI tasks](../openspec/changes/bootstrap-local-stack/tasks.md) |
| Phase 0 | Built: [offline agent](../openspec/specs/offline-agent/spec.md) · [archived change](../openspec/changes/archive/2026-12-29-run-offline-agent/proposal.md) |
| Phase 0 → v0.1 | [Review a local change](../openspec/changes/review-local-change/proposal.md) |
| Phase 0 → v0.1 | [Give feedback from the card](../openspec/changes/human-agent-collaboration/proposal.md) |
| v0.1 | [Authenticate the local operator](../openspec/changes/authenticate-local-operator/proposal.md) |
| v0.1 | [Define checks and artifacts](../openspec/changes/define-checks-and-artifacts/proposal.md) |
| v0.1 | [Restore a pending approval](../openspec/changes/resume-approved-run/proposal.md) |
| v0.1 | [Isolate workspaces](../openspec/changes/isolate-agent-workspaces/proposal.md) |
| v0.1 | [Run OpenCode](../openspec/changes/integrate-opencode-runtime/proposal.md) |
| v0.1 | [Recover interrupted execution](../openspec/changes/recover-interrupted-execution/proposal.md) |
| v0.1 | [Project run state onto the board](../openspec/changes/project-board-from-runs/proposal.md) |
| v0.1 | [Collect work in a backlog](../openspec/changes/add-backlog/proposal.md) |
| v0.1 | [Reuse valid stage results](../openspec/changes/reuse-stage-results/proposal.md) |
| v0.1 | [Classify risk and route reviews](../openspec/changes/classify-risk/proposal.md) |
| v0.2 | [Supervise runs](../openspec/changes/supervise-runs/proposal.md) |
| v0.2 | [Link cards that belong together](../openspec/changes/link-cards/proposal.md) |
| v0.2 | [Pull ready work automatically](../openspec/changes/pull-ready-work/proposal.md) |
| v0.2 | [Let users adjust how much runs by itself](../openspec/changes/add-settings/proposal.md) |
| v0.2 | [Remember what a project has learned](../openspec/changes/add-project-knowledge/proposal.md) |
| v0.4 | [Trigger a deployment for low-risk changes](../openspec/changes/trigger-deployments/proposal.md) |
| v0.5 | [Talk to one Chief of staff for the board](../openspec/changes/add-chief-of-staff/proposal.md) |

## Shared vocabulary

- **Card** — The requested change and how to verify it.
- **Column** — The board view of one stage in the published workflow, except for the two system columns.
- **Risk** — How much damage a change could do, also called severity.
- **System column** — Built in and not a stage. The **Backlog** comes first and holds cards without a run. **Closed** comes last and holds ended ones.
- **Ready** — A person released this revision of a card for work.
- **Goal** — A card that groups others and never runs itself.
- **Project knowledge** — Short entries that a person accepted and agents receive.
- **Stage** — An agent task, a check or a human-only Manual step.
- **Gate** — A condition for leaving the stage, shown on the card.
- **Conversation** — Everything said on one card, divided by stage.
- **Run** — One execution of the card's saved workflow.
- **Stage run** — One visit to a stage within a workflow run.
- **Attempt** — One try at an assignment in that stage run.
- **Run saga** — The one handler in Execution that routes every run.
- **Human wait** — A pending approval, required question, Manual result or pause.
- **Lead** — Proposes workers inside a stage. **Supervisor** — A deterministic watchdog across stages in v0.2. **Chief of staff** — An optional agent in v0.5 that answers for the whole board and decides nothing.

## Before changing code

- Follow the [OpenSpec workflow](../CONTRIBUTING.md#openspec) for behaviour changes.
- Check [existing ADRs](adr/README.md) and [when to add one](adr/README.md#when-to-add-an-adr).
- Read [the current milestone](ROADMAP.md#phase-0) and the relevant section above.
- Keep existing runs on their saved versions. Recheck stricter permissions.
- If an edit might already have happened, inspect it before trying again.
- Use fake agents first. Follow [contribution guidance](../CONTRIBUTING.md) and [repository instructions](../AGENTS.md). [Claude](../CLAUDE.md) imports the same instructions.

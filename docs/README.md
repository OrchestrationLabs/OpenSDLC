# OpenSDLC in one minute

[Project overview](../README.md) · [Coding instructions](../AGENTS.md)

- **Goal** — Give developers one board to assign work to agents, check results and decide when to intervene.
- **Status** — Early development. No release yet.
- **Built** — [API, UI, database and CI](../src/backend/README.md#run-everything), and an [offline agent](../src/backend/README.md#offline-agent) that no screen uses yet.
- **Build next** — The [stage thread](../openspec/changes/human-agent-collaboration/tasks.md), then the [two-column demo](../openspec/changes/review-local-change/tasks.md).
- **Phase 0 exit** — Answer a question, approve a plan and see a fake patch.
- **v0.1 goal** — A tested local patch. No push, pull request, merge or production access in v0.1.

**Proposed** means a design awaiting evidence. **Idea** means parked for later. None implies shipped code.

## Why OpenSDLC?

[Vibe Kanban](https://vibekanban.com/docs/workspaces/index) organizes coding sessions in workspaces. OpenSDLC is for teams that want each column to define the work, required evidence and approval rules. The stage thread shows why a card advanced or stopped.

SDLC means software development life cycle. Through v0.5 the scope is code changes from request to review, including optional draft PRs. Deployment stays outside the workflow.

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
- **Connections** — [Accounts](INTEGRATIONS.md#provider-access) · [Memory](INTEGRATIONS.md#agent-access-and-memory) · [MCP server](INTEGRATIONS.md#mcp-server) · [Worker tools](INTEGRATIONS.md#external-tools-for-workers)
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
| v0.1 | [Reuse valid stage results](../openspec/changes/reuse-stage-results/proposal.md) |
| v0.1 | [Classify risk and route reviews](../openspec/changes/classify-risk/proposal.md) |
| v0.2 | [Supervise runs](../openspec/changes/supervise-runs/proposal.md) |

## Shared vocabulary

- **Card** — The requested change and how to verify it.
- **Column** — The board view of one stage in the published workflow.
- **Stage** — An agent task, a check or a human-only Manual step.
- **Gate** — A condition for leaving the stage, shown in its thread.
- **Run** — One execution of the card's saved workflow.
- **Stage run** — One visit to a stage within a workflow run.
- **Attempt** — One try at an assignment in that stage run.
- **Run saga** — The one handler in Execution that routes every run.
- **Human wait** — A pending approval, required question, Manual result or pause.
- **Lead** — Proposes workers inside a stage. **Supervisor** — A deterministic watchdog across stages in v0.2.

## Before changing code

- Follow the [OpenSpec workflow](../CONTRIBUTING.md#openspec) for behaviour changes.
- Check [existing ADRs](adr/README.md) and [when to add one](adr/README.md#when-to-add-an-adr).
- Read [the current milestone](ROADMAP.md#phase-0) and the relevant section above.
- Keep existing runs on their saved versions. Recheck stricter permissions.
- If an edit might already have happened, inspect it before trying again.
- Use fake agents first. Follow [contribution guidance](../CONTRIBUTING.md) and [repository instructions](../AGENTS.md). [Claude](../CLAUDE.md) imports the same instructions.

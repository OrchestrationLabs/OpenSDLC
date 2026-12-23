# OpenSDLC in one minute

[Project overview](../README.md) · [Coding instructions](../AGENTS.md)

- **Goal** — Give developers one board to assign work to agents, check results and decide when to intervene.
- **Status** — Design phase. The proposed stack and all proposed decisions still need testing.
- **Build first** — [.NET API](../openspec/changes/bootstrap-local-stack/tasks.md#api) and [React app](../openspec/changes/bootstrap-local-stack/tasks.md#ui), then [local startup and CI](ROADMAP.md#phase-0).
- **Finish line** — A tested local patch. No push, pull request, merge or production access in v0.1.

## Read only what you need

| Question | Open |
| --- | --- |
| What does the developer click? | [Product](PRODUCT.md) |
| How do we implement it and why? | [Architecture and decisions](ARCHITECTURE.md) |
| How do OpenCode, model accounts and MCP connect? | [Integrations](INTEGRATIONS.md) |
| What do we build next and how do we test it? | [Roadmap](ROADMAP.md) · [Proposals](#proposals) |

## Quick links

- **Board** — [PAY-42 walkthrough](PRODUCT.md#walkthrough) · [Agent library](PRODUCT.md#create-an-agent) · [Columns](PRODUCT.md#configure-a-column) · [Multiple agents](PRODUCT.md#more-than-one-agent) · [Approvals](PRODUCT.md#human-review)
- **Backend** — [ADR index](adr/README.md) · [Workflow rules](ARCHITECTURE.md#workflow-rules) · [Recovery](ARCHITECTURE.md#approval-and-recovery) · [Internal examples](ARCHITECTURE.md#developer-examples)
- **Connections** — [Accounts](INTEGRATIONS.md#provider-access) · [Memory](INTEGRATIONS.md#agent-access-and-memory) · [MCP server](INTEGRATIONS.md#mcp-server) · [Worker tools](INTEGRATIONS.md#external-tools-for-workers)
- **Verification** — [First tasks](ROADMAP.md#phase-0) · [Scenarios and tasks](#proposals) · [Evaluation](ARCHITECTURE.md#evaluation)

## Proposals

Use OpenSpec as the internal backlog. Each proposal links to its design, scenarios and tasks. All work below is planned.

| Milestone | Change |
| --- | --- |
| Phase 0 | [Start the local stack](../openspec/changes/bootstrap-local-stack/proposal.md) · [API, UI, Aspire and CI tasks](../openspec/changes/bootstrap-local-stack/tasks.md) |
| Phase 0 | [Run a fake agent offline](../openspec/changes/run-offline-agent/proposal.md) |
| v0.1 | [Restore a pending approval](../openspec/changes/resume-approved-run/proposal.md) |
| v0.1 | [Isolate workspaces](../openspec/changes/isolate-agent-workspaces/proposal.md) |
| v0.1 | [Run OpenCode](../openspec/changes/integrate-opencode-runtime/proposal.md) |
| v0.1 | [Recover interrupted execution](../openspec/changes/recover-interrupted-execution/proposal.md) |
| v0.1 | [Review a local change](../openspec/changes/review-local-change/proposal.md) |
| v0.1 | [Move cards without running agents](../openspec/changes/separate-card-movement/proposal.md) |
| v0.1 | [Give feedback from the card](../openspec/changes/human-agent-collaboration/proposal.md) |

## Shared vocabulary

- **Card** — The requested change and how to verify it.
- **Column** — Where the card appears. The active stage can be elsewhere.
- **Stage** — An agent task, a check or a human decision.
- **Run** — One execution of the card's saved workflow.
- **Attempt** — One try at an assignment within that run.

## Before changing code

- Follow the [OpenSpec workflow](../CONTRIBUTING.md#openspec) for behaviour changes.
- Check [existing ADRs](adr/README.md) and [when to add one](adr/README.md#when-to-add-an-adr).
- Read [the current milestone](ROADMAP.md#phase-0) and the relevant section above.
- Keep existing runs on their saved versions. Recheck stricter permissions.
- If an edit might already have happened, inspect it before trying again.
- Use fake agents first. Follow [contribution guidance](../CONTRIBUTING.md) and [repository instructions](../AGENTS.md). [Claude](../CLAUDE.md) imports the same instructions.

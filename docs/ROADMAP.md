# Roadmap

[Start here](README.md) · [OpenSpec backlog](README.md#proposals)

## Phase 0

**Get the application running locally.** Start the [API and UI](../openspec/changes/bootstrap-local-stack/tasks.md) in parallel. Connect them with Aspire and PostgreSQL. Verify the build and [offline agent](../openspec/changes/run-offline-agent/tasks.md) in CI.

## v0.1

**Deliver one tested local change.** Build the [board and review flow](../openspec/changes/review-local-change/tasks.md) alongside the [execution work](README.md#proposals). Finish when a second developer can review a plan and inspect a tested patch without touching the original checkout.

The demo includes [stage conversations and clarification](../openspec/changes/human-agent-collaboration/proposal.md) and [safe card movement](../openspec/changes/separate-card-movement/proposal.md).

## Later milestones

| Milestone | Direction |
| --- | --- |
| v0.2 · Multi-agent execution | Sequential and parallel assignments, typed handoffs, bounded corrections, conflict resolution and separately approved draft PRs. |
| v0.3 · Workflow designer | Graph editing, conditions, history, version comparison and templates for bugs, features, documentation and regulated reviews. |
| v0.4 · Integrations | Import GitHub issues and extend PR handling. Explore [read-only MCP](INTEGRATIONS.md#mcp-server) and optional [native OpenSpec](INTEGRATIONS.md#openspec). |
| v0.5 · Advanced orchestration | Supervisors, voting, custom activities, skills, external tools and project memory. |
| v1.0 · Stable release | Reproducible self-hosting, provider switching, explainable approvals, upgrades, migration, retention and restore drills. |

Later options include [inline comments, forms, mentions and feedback routing](../openspec/changes/human-agent-collaboration/design.md#later-options), plus [configurable re-entry, selective reruns and branching](../openspec/changes/separate-card-movement/design.md#later-column-settings).

<details>
<summary>Early technical dependencies</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/roadmap.dark.png">
  <img alt="The API and React app feed the local stack and CI. The board and agent integrations meet in a tested local patch." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

</details>

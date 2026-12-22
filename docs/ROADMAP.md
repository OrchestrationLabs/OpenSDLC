# Roadmap

[Start here](README.md) · [OpenSpec proposals](README.md#proposals) · [GitHub milestones](https://github.com/OrchestrationLabs/OpenSDLC/milestones) · [Issues](https://github.com/OrchestrationLabs/OpenSDLC/issues)

These are goals without target dates. GitHub tracks progress. OpenSpec holds scenarios and tasks.

## Phase 0

**Technical validation** — Prove that a review survives restart and interrupted agent work can resume or pause safely without a duplicate edit.

## v0.1

**First local demo** — Take PAY-42 from a Kanban card to a tested local patch with one developer, one repository and human plan review.

## Later milestones

| Milestone | Direction |
| --- | --- |
| v0.2 · Multi-agent execution | Sequential and parallel assignments, typed handoffs, bounded corrections, conflict resolution and separately approved draft PRs. |
| v0.3 · Workflow designer | Graph editing, conditions, history, version comparison and templates for bugs, features, documentation and regulated reviews. |
| v0.4 · Integrations | Import GitHub issues and extend PR handling. Explore [read-only MCP](INTEGRATIONS.md#mcp-server) and optional [native OpenSpec](INTEGRATIONS.md#openspec). |
| v0.5 · Advanced orchestration | Supervisors, voting, custom activities, skills, external tools and project memory. |
| v1.0 · Stable release | Reproducible self-hosting, provider switching, explainable approvals, upgrades, migration, retention and restore drills. |

<details>
<summary>Early technical dependencies</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/roadmap.dark.png">
  <img alt="Elsa and OpenCode experiments converge on a recovery test before the local demo and later extensions." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

</details>

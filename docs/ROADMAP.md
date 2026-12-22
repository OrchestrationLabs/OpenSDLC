# Roadmap

[Start here](README.md) · [OpenSpec proposals](README.md#proposals) · [GitHub milestones](https://github.com/OrchestrationLabs/OpenSDLC/milestones) · [Issues](https://github.com/OrchestrationLabs/OpenSDLC/issues)

These are goals without target dates. Track work in GitHub Issues and behavioural changes in OpenSpec.

## Phase 0

**Get the application running locally.** Start the API and UI in parallel.

| Start | Outcome |
| --- | --- |
| [#13](https://github.com/OrchestrationLabs/OpenSDLC/issues/13) Backend | A buildable .NET solution with an API and tested module boundaries. |
| [#14](https://github.com/OrchestrationLabs/OpenSDLC/issues/14) Frontend | A React and TypeScript page that shows API connectivity. |
| [#15](https://github.com/OrchestrationLabs/OpenSDLC/issues/15) Local stack | One Aspire command starts both apps and PostgreSQL. |
| [#16](https://github.com/OrchestrationLabs/OpenSDLC/issues/16) CI | Pull requests run checks. Main produces build artifacts. |
| [#4](https://github.com/OrchestrationLabs/OpenSDLC/issues/4) Offline agent | A fake agent returns a predictable result without credentials. |

**Done when** a second developer can start the stack from a clean checkout, see the UI reach the API, verify persistence and run the offline check. CI passes without a paid provider.

## v0.1

**Deliver one tested local change.** Work on the board and integrations in parallel once the foundation is ready.

- **UI** — Build the Kanban board [#9](https://github.com/OrchestrationLabs/OpenSDLC/issues/9), then add the review inbox and timeline [#10](https://github.com/OrchestrationLabs/OpenSDLC/issues/10).
- **Execution** — Connect Elsa [#5](https://github.com/OrchestrationLabs/OpenSDLC/issues/5). Isolate workspaces [#6](https://github.com/OrchestrationLabs/OpenSDLC/issues/6) before running OpenCode [#7](https://github.com/OrchestrationLabs/OpenSDLC/issues/7). Check interrupted execution [#8](https://github.com/OrchestrationLabs/OpenSDLC/issues/8).
- **Demo** — Review a plan, run it against a disposable copy and inspect the tested patch [#11](https://github.com/OrchestrationLabs/OpenSDLC/issues/11). Any small reproducible bug works.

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
  <img alt="The API and React app feed the local stack and CI. The board and agent integrations meet in a tested local patch." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

</details>

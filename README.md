<p align="center">
  <img src="docs/assets/orchestration-labs.png" width="88" alt="Orchestration Labs">
</p>

# OpenSDLC

**An open-source Kanban board for coordinating AI coding agents.**

- Configure columns, agents and review rules in the UI.
- Follow a card from the first requirement to a tested change.
- Inspect the plan, patch and checks before approving the next action.

> **Design phase.** The board is a concept. No runnable release yet.

![Board concept. PAY-42 needs plan approval before the coding agent can begin.](docs/assets/board.svg)

**Example only** — PAY-42 is a fictional bug. A payment event arrives twice. A research agent proposes a fix. You approve the plan, the coding agent edits a temporary copy and a test checks that only one notification goes out.

- **Start here** — Build the [.NET API](openspec/changes/bootstrap-local-stack/tasks.md#api) and [React app](openspec/changes/bootstrap-local-stack/tasks.md#ui) in parallel. See [Phase 0](docs/ROADMAP.md#phase-0).
- **First demo** — Restore an interrupted review and produce one local patch, even after a repeated approval.
- **Later** — Coordinate multiple agents, connect assistants over MCP and open draft pull requests.
- **Provider choice** — Start with OpenCode. Keep the workflow independent of the model provider.

## Explore OpenSDLC

[Start here](docs/README.md) · [Product](docs/PRODUCT.md) · [Architecture](docs/ARCHITECTURE.md) · [Integrations](docs/INTEGRATIONS.md) · [Roadmap](docs/ROADMAP.md)

- **Configure the board** — [Create an agent](docs/PRODUCT.md#create-an-agent) → [Set up a column](docs/PRODUCT.md#configure-a-column) → [Choose review rules](docs/PRODUCT.md#human-review).
- **Work on a card** — [Give feedback](docs/PRODUCT.md#give-feedback) · [Move without running agents](docs/PRODUCT.md#move-a-card).
- **Check the design** — [Architecture decisions (ADRs)](docs/adr/README.md) · [Supervisor mode](docs/PRODUCT.md#more-than-one-agent) · [MCP server](docs/INTEGRATIONS.md#mcp-server).
- **Contribute** — [Active proposals](docs/README.md#proposals) · [Report a bug or suggest a feature](https://github.com/OrchestrationLabs/OpenSDLC/issues) · [OpenSpec workflow](CONTRIBUTING.md#openspec) · [Contributor guide](CONTRIBUTING.md) · [Coding agents](AGENTS.md) · [Claude Code](CLAUDE.md).

## Authors

[Panagiotis Kompis](https://github.com/PKompis) · [Chronis Kyriakidis](https://github.com/kyriakidischronis)  
A project by [Orchestration Labs](https://github.com/OrchestrationLabs).

## License

[MIT](https://github.com/OrchestrationLabs/OpenSDLC/blob/main/LICENSE)

<p align="center">
  <img src="docs/assets/orchestration-labs.png" width="88" alt="Orchestration Labs">
</p>

# OpenSDLC

**An open-source Kanban board for coordinating AI coding agents.**

- Configure columns, agents and review rules in the UI.
- Follow a card from the first requirement to a tested change.
- Inspect the plan, patch and checks before approving the next action.

> **Early development.** The API, the UI and the database start locally. The board is still a concept and there is no release.

![Board concept. PAY-42 needs plan approval before the coding agent can begin.](docs/assets/board.svg)

**Proposed v0.1 example** — PAY-42 is a fictional bug. A payment event arrives twice. Research reproduces the bug. In Planning you approve the proposed fix, the coding agent edits a temporary copy and a test checks that only one notification goes out.

- **Works today** — [Start everything with one command](src/backend/README.md#run-everything). Start a run, read the plan of a [scripted agent](src/backend/README.md#offline-agent), answer its question and see the revised plan.
- **Next** — Show the run as a card in [two columns](openspec/changes/review-local-change/tasks.md) and approve its plan with a separate control. See [Phase 0](docs/ROADMAP.md#phase-0).
- **First demo** — Answer a fake agent’s question, approve its plan and see a simulated patch. No external runtime required.
- **Later** — Coordinate multiple agents, connect assistants over MCP and open draft pull requests.
- **Provider choice** — Evaluate OpenCode after the offline demo. Keep the workflow independent of the model provider.

## Explore OpenSDLC

[Start here](docs/README.md) · [Product](docs/PRODUCT.md) · [Architecture](docs/ARCHITECTURE.md) · [Integrations](docs/INTEGRATIONS.md) · [Roadmap](docs/ROADMAP.md)

- **Configure the board** — [Create an agent](docs/PRODUCT.md#create-an-agent) → [Set up a column](docs/PRODUCT.md#configure-a-column) → [Choose review rules](docs/PRODUCT.md#human-review).
- **Work on a card** — [Give feedback](docs/PRODUCT.md#give-feedback) · [Preview a command](docs/PRODUCT.md#move-a-card).
- **Check the design** — [Architecture decisions (ADRs)](docs/adr/README.md) · [Supervisor and Lead](docs/PRODUCT.md#more-than-one-agent) · [MCP server](docs/INTEGRATIONS.md#mcp-server).
- **Contribute** — [Active proposals](docs/README.md#proposals) · [Report a bug or suggest a feature](https://github.com/OrchestrationLabs/OpenSDLC/issues) · [OpenSpec workflow](CONTRIBUTING.md#openspec) · [Contributor guide](CONTRIBUTING.md) · [Coding agents](AGENTS.md) · [Claude Code](CLAUDE.md).

## Authors

[Panagiotis Kompis](https://github.com/PKompis) · [Chronis Kyriakidis](https://github.com/kyriakidischronis)  
A project by [Orchestration Labs](https://github.com/OrchestrationLabs).

## License

[MIT](https://github.com/OrchestrationLabs/OpenSDLC/blob/main/LICENSE)

<p align="center">
  <img src="docs/assets/orchestration-labs.png" width="88" alt="Orchestration Labs">
</p>

# <img src="src/frontend/public/logo.svg" height="26" alt=""> OpenSDLC

**An open-source software factory. AI agents do the work, you approve what matters.**

- Line up work in a backlog and follow it across one board.
- Configure columns, agents and review rules in the UI.
- Follow a card from the first requirement to a tested change.
- Inspect the plan, patch and checks before approving the next action.

> **Early development.** The API, the UI and the database start locally. A first board with two columns works with a simulated agent. There is no release.

![Board concept. Locked Backlog and Closed columns frame the workflow. PAY-42 needs plan approval before the coding agent can begin.](docs/assets/board.svg)

**Proposed v0.1 example** — PAY-42 is a fictional bug. A payment event arrives twice. Research reproduces the bug. In Planning you approve the proposed fix, the coding agent edits a temporary copy and a test checks that only one notification goes out.

- **Works today** — [Start everything with one command](src/backend/README.md#run-everything). Start a run, read the plan of a [scripted agent](src/backend/README.md#offline-agent), answer its question, approve the revised plan with a separate control and see a simulated patch. The run is a card that moves through two columns.
- **Next** — Three [v0.1 experiments](docs/ROADMAP.md#v01): the workflow runtime, OpenCode and the sandbox.
- **Later** — Pull ready work from the [backlog](docs/PRODUCT.md#the-backlog) automatically, coordinate multiple agents, connect assistants over MCP, open draft pull requests and start your deployment pipeline for low-risk changes.
- **Provider choice** — Evaluate OpenCode in v0.1. Keep the workflow independent of the model provider.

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

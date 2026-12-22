<p align="center">
  <img src="docs/assets/orchestration-labs.png" width="88" alt="Orchestration Labs">
</p>

# OpenSDLC

**Orchestrate AI coding agents from requirements to pull requests.**

OpenSDLC is an open-source, provider-agnostic platform in development. Its Kanban board gives a team one place to define how work moves, which agents handle each stage, and when a person needs to make a decision.

> [!NOTE]
> **Design phase.** No runnable release yet. The first demo will take one bug report to a tested local diff. Publishing a pull request comes later.

[Product](docs/PRODUCT.md) · [Architecture](docs/ARCHITECTURE.md) · [Roadmap](docs/ROADMAP.md) · [Decisions](docs/adr/README.md) · [Contributing](CONTRIBUTING.md)

## One card, from report to review

A payment event arrives twice. The customer should receive one notification. A developer puts that acceptance criterion on a card and asks an agent to reproduce the bug.

![Reproduce the duplicate notification, review the plan, implement the fix and check the replay test.](docs/assets/diagrams/overview.png)

[Mermaid source](docs/assets/diagrams/overview.mmd)

If the developer closes the app during review, the same plan should be waiting after restart. Approving it twice should still produce one implementation attempt.

[Configure a column](docs/WORKFLOW_CONFIGURATION.md) · [Coordinate agents](docs/AGENT_ORCHESTRATION.md) · [Set review rules](docs/HUMAN_IN_THE_LOOP.md)

## What teams will control

| On the board | Behind each card |
| --- | --- |
| Define your own stages | Assign one agent or several, with explicit inputs and expected results. |
| Choose when to step in | Let routine changes proceed after checks pass. Pause for sensitive changes or missing evidence. |
| Inspect the work | Trace a decision back to the exact plan, diff and test results a reviewer saw. |
| Choose the runtime | Start with OpenCode and keep provider details outside workflow definitions. |

## Development roadmap

- **Phase 0** — Test whether Elsa and OpenCode can recover safely from an interrupted run.
- **v0.1** — Demonstrate one complete local workflow with a human review.
- **v0.2 and beyond** — Add parallel agents, draft pull requests and visual workflow editing.

The [roadmap](docs/ROADMAP.md) defines how to verify each milestone. The [decision records](docs/adr/README.md) explain which design choices are still open.

## Authors

[Panagiotis Kompis](https://github.com/PKompis) · [Chronis Kyriakidis](https://github.com/kyriakidischronis)  
A project by [Orchestration Labs](https://github.com/OrchestrationLabs).

## License

[MIT](https://github.com/OrchestrationLabs/OpenSDLC/blob/main/LICENSE)

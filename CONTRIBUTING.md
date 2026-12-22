# Contributing to OpenSDLC

Start with the [first demo](docs/PRODUCT.md) and [Phase 0 tasks](docs/ROADMAP.md). The project is in design. There is no application build or test command yet.

## Propose a change

1. Pick a specific outcome. For a new behaviour, describe the card, the action and what the operator should see.
2. Check the [architecture](docs/ARCHITECTURE.md) and [open decisions](docs/adr/README.md). If a proposal changes a boundary, explain the alternative and what evidence would settle the choice.
3. Open a focused pull request. Include reproduction steps, expected and observed results, and any untested failure cases. Keep examples synthetic and remove credentials and private traces.

## Review checklist

- Follow changed links from the rendered Markdown. Preview diagrams and parse changed YAML examples.
- Distinguish design proposals from working features. Mark roadmap items complete only with reproducible evidence.
- For an integration experiment, record exact versions, setup, the interruption point and the resulting state after restart. Identify which calls used fakes.
- Ask another contributor to reproduce the result before changing a decision to Accepted.

Coding assistants should follow [AGENTS.md](AGENTS.md). [CLAUDE.md](CLAUDE.md) imports the same instructions.

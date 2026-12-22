# Contributing to OpenSDLC

Start with the [first demo](docs/PRODUCT.md) and [Phase 0 tasks](docs/ROADMAP.md). The project is in design. There is no application build or test command yet.

## Propose a change

1. Pick a specific outcome. For a new behaviour, describe the card, the action and what the operator should see.
2. Check the [architecture](docs/ARCHITECTURE.md) and [relevant ADRs](docs/adr/README.md). Refine an existing proposal or [add an ADR](docs/adr/README.md#when-to-add-an-adr) for a new choice or replacement. Link it from the index, affected guides and PR.
3. Open a focused pull request. Include reproduction steps, expected and observed results, and any untested failure cases. Keep examples synthetic and remove credentials and private traces.

## Review checklist

- Keep user settings in [the UI guide](docs/PRODUCT.md). Put implementation examples behind expandable sections.
- After editing diagram sources, run `python scripts/render_diagrams.py` with Graphviz and PyMuPDF installed. Check both themes.

- Follow changed links from the rendered Markdown. Check every page is reachable from the [overview](README.md). Preview diagrams and parse [internal examples](docs/ARCHITECTURE.md#developer-examples).
- Distinguish design proposals from working features. Mark roadmap items complete only with reproducible evidence.
- For an integration experiment, record exact versions, setup, the interruption point and the resulting state after restart. Identify which calls used fakes.
- Ask another contributor to reproduce the result before changing a decision to Accepted.

Coding assistants should follow [AGENTS.md](AGENTS.md). [CLAUDE.md](CLAUDE.md) imports the same instructions.

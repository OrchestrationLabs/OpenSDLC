# Contributing to OpenSDLC

Start with the [first demo](docs/PRODUCT.md) and [active proposals](docs/README.md#proposals). The project is in design. There is no application build or test command yet.

## Track work

- Check the [roadmap](docs/ROADMAP.md) for direction and [milestones](https://github.com/OrchestrationLabs/OpenSDLC/milestones) for progress.
- Pick an [issue](https://github.com/OrchestrationLabs/OpenSDLC/issues). Coordinate ownership and dependencies there. Link its OpenSpec change instead of duplicating tasks.
- Reference the issue and proposal in the PR. Close the issue when the implementation is verified. Record reproducible evidence in the relevant ADR.

## Propose a change

1. Pick a specific outcome. For a new behaviour, describe the card, the action and what the operator should see.
2. Check the [architecture](docs/ARCHITECTURE.md) and [relevant ADRs](docs/adr/README.md). Refine an existing proposal or [add an ADR](docs/adr/README.md#when-to-add-an-adr) for a new choice or replacement. Link it from the index, affected guides and PR.
3. Open a focused pull request. Include reproduction steps, expected and observed results, and any untested failure cases. Keep examples synthetic and remove credentials and private traces.

## OpenSpec

Use [OpenSpec](https://github.com/Fission-AI/OpenSpec) for features and changes to expected behaviour. Skip it for docs, refactors and fixes that restore existing behaviour.

- **Current behaviour** lives in `openspec/specs/`. It starts empty while OpenSDLC is in design.
- **Proposals** live in `openspec/changes/`. Start with [approval recovery](openspec/changes/resume-approved-run/proposal.md).
- **Architecture** belongs in [ADRs](docs/adr/README.md). Link them from the change design.

Use Node.js 22.20+ and the same CLI for Codex, Claude Code or manual work. The repository is already initialized.

```sh
npm install -g @fission-ai/openspec@2.4.2
openspec list --specs
openspec list
openspec status --change resume-approved-run
openspec validate --all --strict
```

1. Reuse a matching change or run `openspec new change <name>`. Follow `openspec status --change <name>` and `openspec instructions <artifact> --change <name>`.
2. Write the proposal, changed requirements and scenarios, design and tasks. Link the proposal from the [docs index](docs/README.md#proposals). Review scope before coding.
3. Test each scenario, check off completed tasks and run strict validation. Link the change and evidence in the PR. Validation checks structure only.
4. After the implementation merges, run `openspec archive <name>` in a follow-up PR. Review the updated specs, repair moved links and examples, then rerun strict validation.

## Review checklist

- Keep user settings in [the UI guide](docs/PRODUCT.md). Put implementation examples behind expandable sections.
- After editing diagram sources, run `python scripts/render_diagrams.py` with Graphviz and PyMuPDF installed. Check both themes.

- Follow changed links from the rendered Markdown. Check every page is reachable from the [overview](README.md). Preview diagrams and parse [internal examples](docs/ARCHITECTURE.md#developer-examples).
- Distinguish design proposals from working features. Mark roadmap items complete only with reproducible evidence.
- For an integration experiment, record exact versions, setup, the interruption point and the resulting state after restart. Identify which calls used fakes.
- Ask another contributor to reproduce the result before changing a decision to Accepted.

Coding assistants should follow [AGENTS.md](AGENTS.md). [CLAUDE.md](CLAUDE.md) imports the same instructions.

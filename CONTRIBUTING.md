# Contributing to OpenSDLC

Start with [Phase 0](docs/ROADMAP.md#phase-0). Pick the API or UI to work on independently. The project is in design. Build and test the API with the [verification commands](AGENTS.md#verification).

## Track work

- Pick a change from the [OpenSpec backlog](docs/README.md#proposals). Start with [API or UI](openspec/changes/bootstrap-local-stack/tasks.md).
- Check open PRs before starting. Coordinate with your teammate or open a draft PR linking the tasks you own. Record dependencies alongside the tasks.
- Keep one checklist per change. Mark tasks complete after verification and include evidence in the PR. Small setup fixes can go straight to a PR.
- Use [GitHub Issues](https://github.com/OrchestrationLabs/OpenSDLC/issues) for external bug reports, requests and discussion. Link existing reports when relevant. No issue is required.

## Propose a change

1. Pick a specific outcome. For a new behaviour, describe the card, the action and what the operator should see.
2. Check the [architecture](docs/ARCHITECTURE.md) and [relevant ADRs](docs/adr/README.md). Refine an existing proposal or [add an ADR](docs/adr/README.md#when-to-add-an-adr) for a new choice or replacement. Link it from the index, affected guides and PR.
3. Open a focused pull request. Include reproduction steps, expected and observed results, and any untested failure cases. Keep examples synthetic and remove credentials and private traces.

## OpenSpec

Use [OpenSpec](https://github.com/Fission-AI/OpenSpec) for features and changes to expected behaviour. Skip it for routine setup, CI fixes, docs, refactors and fixes that restore existing behaviour.

- **Current behaviour** lives in `openspec/specs/`. It starts empty while OpenSDLC is in design.
- **Proposals** live in `openspec/changes/`. Start with [local startup](openspec/changes/bootstrap-local-stack/proposal.md).
- **Architecture** belongs in [ADRs](docs/adr/README.md). Link them from the change design.

Use Node.js 22.20+ and the same CLI for Codex, Claude Code or manual work. The repository is already initialized.

```sh
npm install -g @fission-ai/openspec@2.4.2
openspec list --specs
openspec list
openspec status --change bootstrap-local-stack
openspec validate --all --strict
```

1. Reuse a matching change or run `openspec new change <name>`. Follow `openspec status --change <name>` and `openspec instructions <artifact> --change <name>`.
2. Write the proposal, changed requirements and scenarios, design and tasks. Link the proposal from the [docs index](docs/README.md#proposals). Review scope before coding.
3. Test each scenario, check off completed tasks and run strict validation. Link the change and evidence in the PR. Validation checks structure only.
4. After the implementation merges, run `openspec archive <name>` in a follow-up PR. Review the updated specs, repair moved links and examples, then rerun strict validation.

## Review checklist

- Keep user settings in [the UI guide](docs/PRODUCT.md). Put implementation examples behind expandable sections.
- After editing diagram sources, run `python scripts/render_diagrams.py` with Graphviz, PyMuPDF and the DejaVu Sans font installed. Check both themes. Commit only the images whose sources changed.

- Follow changed links from the rendered Markdown. Check every page is reachable from the [overview](README.md). Preview diagrams and parse [internal examples](docs/ARCHITECTURE.md#developer-examples).
- Distinguish design proposals from working features. Mark roadmap items complete only with reproducible evidence.
- For an integration experiment, record exact versions, setup, the interruption point and the resulting state after restart. Identify which calls used fakes.
- Ask another contributor to reproduce the result before changing a decision to Accepted.

Coding assistants should follow [AGENTS.md](AGENTS.md). [CLAUDE.md](CLAUDE.md) imports the same instructions.

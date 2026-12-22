# OpenSDLC documentation

[Project overview](../README.md) · [Roadmap](ROADMAP.md) · [Contributing](../CONTRIBUTING.md)

**New here?** Start with [one card moving through the board](PRODUCT.md#walkthrough). It explains what happens when a developer approves a plan, asks for changes or sees a failed test. The project is in design. The examples describe intended behaviour.

## Choose a path

| I want to… | Start here | Read next if needed |
| --- | --- | --- |
| Understand the product | [Board and walkthrough](PRODUCT.md) | [Column settings](WORKFLOW_CONFIGURATION.md) |
| Build the first demo | [Phase 0 tasks](ROADMAP.md) | [Architecture](ARCHITECTURE.md) and [fixture checks](EVALUATION.md) |
| Review a design choice | [Six questions behind the architecture](adr/README.md) | [Why a Git worktree alone is insufficient](adr/0006-workspace-isolation.md) |
| Connect an assistant | [OpenSDLC as an MCP server](MCP.md) | [Tools available to workers](AGENT_PROFILES.md#skills-and-mcp-extensions) |

## Designing a workflow

A **card** describes the requested change. A **column** shows where it is. A **stage** defines the work to do there. A **run** records one execution of the workflow for that card. An **attempt** records one try at an assignment.

For PAY-42, the *Plan review* column contains a human decision. The *Implementation* column assigns a coding agent. A future version could hide several steps behind that same column.

| Question | Reference |
| --- | --- |
| Which steps run, and where does a failed check go? | [Workflow configuration](WORKFLOW_CONFIGURATION.md) |
| Which instructions, model, tools and context does an agent receive? | [Agent profiles](AGENT_PROFILES.md) |
| How do several agents divide work and combine patches? | [Agent orchestration](AGENT_ORCHESTRATION.md) |
| When must a person approve a change? | [Human review](HUMAN_IN_THE_LOOP.md) |
| Which accounts and subscriptions can a run use? | [Provider access and unresolved checks](PROVIDER_ACCESS.md) |

## What to build first

Prove that a pending approval survives a restart and that a lost connection cannot cause duplicate edits. Then demonstrate one local card with a single agent per automated stage. Parallel work, supervisors, external integrations and long-term memory can follow independently.

The [roadmap](ROADMAP.md) defines delivery milestones. The [evaluation guide](EVALUATION.md) defines the evidence needed to claim success. The [architecture](ARCHITECTURE.md) describes the proposed implementation. The [decision records](adr/README.md) explain why each choice is still open.

For repository changes, read [CONTRIBUTING.md](../CONTRIBUTING.md). Coding assistants should follow [AGENTS.md](../AGENTS.md). [CLAUDE.md](../CLAUDE.md) imports the same rules.

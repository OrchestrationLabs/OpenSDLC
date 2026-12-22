# OpenSDLC delivery roadmap

[Documentation guide](README.md) · [Product](PRODUCT.md) · [Architecture](ARCHITECTURE.md) · [Agent instructions](../AGENTS.md) · [Decision records](adr/README.md)

Each milestone ends in a demonstration. Check a box only when a reviewer can reproduce the result. Workstream A owns workflow and policy. Workstream B owns agent execution and isolation. Review each other’s changes and rotate ownership after the first demo. These are suggested assignments for two maintainers.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/roadmap.dark.png">
  <img alt="Elsa and OpenCode experiments converge on a recovery test before the local demo and later extensions." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

## Phase 0 · Prove the engine boundaries

- [ ] **Joint 01.** Create a synthetic duplicate-notification fixture, a repeatable failing test and a fake agent. Agree on session events, operation IDs, cancellation and artifact schemas.
- [ ] Record the [fixture baseline](EVALUATION.md) and verify that the [fake profile](AGENT_PROFILES.md) needs no credentials. Deny a required tool and confirm zero dispatches.
- [ ] **A02.** Run an Elsa sequence backed by PostgreSQL. Pause on a bookmark, restart the host, deliver the decision twice and demonstrate a single continuation.
- [ ] Review [provider access](PROVIDER_ACCESS.md) for the exact execution mode, record unresolved restrictions and simulate expiry without a paid fallback.
- [ ] **B03.** Start a restricted OpenCode session in a disposable workspace. Stream progress, collect the diff, interrupt the client and verify what can be recovered by session ID.
- [ ] **Joint 04.** Connect the adapter to an Elsa activity. Kill the host between provider acceptance and local acknowledgement. Resume the known session or pause for manual reconciliation. Assert no duplicate edit.
- [ ] Record tested versions, setup commands, limitations and the adopt/replace decision for each engine in ADRs. Add CI for fixture tests and documentation checks.

**Exit gate.** Demonstrate both clean recovery and ambiguous recovery before building the full UI. If reattachment is unavailable, ship explicit manual reconciliation and document the limitation.

## v0.1 · One card to a reviewed local diff

- [ ] **A.** Create and publish a linear board, map configurable columns and snapshot agent assignments. Implement conditional review, always-review and manual steps.
- [ ] **B.** Bind one local repository, prepare isolated workspaces, connect one agent per agent stage, stream redacted events and collect immutable artifacts.
- [ ] **Joint.** Deliver the React board, profile editor, run timeline, approvals panel and local diff review. Support cancel, bounded retry and refresh.
- [ ] Verify first-run setup from a clean checkout and document the exact commands.

**Exit gate.** Run the fixture from [the walkthrough](PRODUCT.md). Request a revised plan, restart while waiting, approve it and see the regression test pass. The original checkout stays clean. No remote branch, PR or merge is created.

## v0.2 · Multi-agent workflows

- [ ] Add parallel and sequential assignments, typed inputs, output dependencies and explicit joins.
- [ ] Route failures through bounded correction loops. Handle conflicting patches and invalidated downstream artifacts.
- [ ] Import a GitHub issue. Allow an authorized operator to approve creation of a draft PR for the tested commit.

**Exit gate.** Two agents edit independent workspaces. A conflict pauses the join. After resolution, tests rerun. Retrying publication cannot create a second PR.

## v0.3 · Visual authoring and observability

- [ ] Edit the same workflow through the board and React Flow. Publish versions with validation and compare changes.
- [ ] Ship templates for bugs, documentation, feature development and regulated review.
- [ ] Add revision comparisons, execution history, intervention metrics and model usage with unknown costs labelled.

**Exit gate.** Publish a new graph while a run is waiting. The waiting run resumes on its original graph. The next card uses the new graph.

## v1.0 direction · Extensibility

- [ ] Evaluate opt-in skill and MCP registration, project-scoped retrieval and repeatable [agent comparisons](EVALUATION.md) separately from the first demo.
- [ ] Prove adapter portability with a second provider running the same contract tests.
- [ ] Evaluate supervisor delegation, consensus and restricted custom activities behind explicit opt-in controls.
- [ ] Measure concurrency and isolation requirements before splitting workers into separate deployments.
- [ ] Document upgrade, migration, recovery and retention procedures. Rehearse restoring a suspended run.

**Exit gate.** A second developer can install the tool, run the fixture, swap providers and explain an approval decision from recorded evidence.

## Optional integration after the local demo

- [ ] Prototype the [read-only MCP server](MCP.md). Demonstrate that an assistant can explain why PAY-42 is waiting without consuming the approval or disclosing data from another project. Keep this experiment outside the v0.1 release gate.

## Regression checklist

| Scenario | Expected result |
|---|---|
| Move the same card twice | One accepted command and one active run |
| Low-risk documentation with passing checks | Continue without interruption under default policy |
| Missing risk evidence or newly touched protected file | Pause before the consequential step |
| Reviewer approves a superseded diff | Reject the stale decision and show the current diff |
| Model quota or retry limit reached | Pause without silent fallback or further attempts |
| Client reconnects after cancellation | Reconstruct terminal status and suppress late success |
| Agent output contains credentials | Redact from logs and block unsafe artifact publication |

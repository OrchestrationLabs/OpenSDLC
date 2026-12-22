# Delivery and testing

[Start here](README.md) · [Architecture decisions](adr/README.md)

- **Now** — Prove recovery before building the full UI.
- **Next** — Deliver one reviewed local change through the board.
- **Evidence** — Mark work complete only when another contributor can reproduce it.

## Phase 0

- [ ] **Together** — Create PAY-42, a failing replay test and a fake agent. Agree on events, operation IDs, cancellation and outputs.
- [ ] **Workflow** — [Approval recovery proposal](../openspec/changes/resume-approved-run/proposal.md) · Save an Elsa wait in PostgreSQL. Restart, submit the same decision twice and count one continuation.
- [ ] **Execution** — Confirm [provider access](INTEGRATIONS.md#provider-access). Run a restricted OpenCode session, stream events, cancel and collect a patch.
- [ ] **Together** — Call OpenCode from an Elsa activity. Stop the host after acceptance, once before saving the session ID and once after. Recover the known session or pause for manual inspection. Never create a duplicate edit.
- [ ] Record tested versions, setup, limits and outcomes in the [relevant ADR](adr/README.md). Automate fixture and doc checks in CI. Review each other's work and rotate after the demo.
- [ ] Verify manual recovery if reconnection is unavailable. Record limitations and how to inspect the original session.

## v0.1

- [ ] Build the linear board, column and agent editors, review inbox, timeline and local diff view.
- [ ] Bind one repository. Save workflow and profile versions. Support manual, always-review and conditional steps, cancellation, bounded retries and refresh.
- [ ] Revise the plan, restart while waiting, approve and verify the fix.
- [ ] Document setup commands from a clean checkout. Keep the original checkout untouched. No remote branch, PR or merge.

## Later milestones

- **v0.2** — Sequential and parallel agents, typed handoffs, bounded corrections, issue import and separately approved draft PRs. Resolve a conflict, rerun tests and retry publication without duplicating the PR.
- **v0.3** — Graph editor, history, version comparison and templates for bugs, docs, features and regulated review. Publish a new version while an older run waits. Both must keep their own routes.
- **After the demo** — Test the optional [read-only MCP server](INTEGRATIONS.md#mcp-server) independently of v0.1.
- **v1.0 direction** — Test conditional assignments, supervisor delegation, voting, custom activities, skills, external tools and project memory. Have another developer install, switch providers and explain an approval from saved evidence.
- **Follow-up idea** — Explore [native OpenSpec support](INTEGRATIONS.md#openspec) after the local demo. No release commitment.
- **Operations** — Measure concurrency before splitting services. Document upgrades, migration and retention. Rehearse restoring a suspended run.

<details>
<summary>Milestone diagram</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/roadmap.dark.png">
  <img alt="Elsa and OpenCode experiments converge on a recovery test before the local demo and later extensions." src="assets/diagrams/roadmap.png">
</picture>

[Mermaid source](assets/diagrams/roadmap.mmd)

</details>

## Acceptance checks

- **PAY-42** — Repeat an event twice and get one notification. A different event must still produce its own notification. Verify the patch independently on a clean copy.
- **Recovery** — A safe pause passes a recovery test but never counts as a completed fix. Separate fake and live results.
- **Regression** — Use the following checks before accepting changes to execution, policy or adapters.

<details>
<summary>Regression checklist</summary>

| Scenario | Expected result |
|---|---|
| Move the same card twice | One accepted command and one active run |
| Low-risk documentation with passing checks | Continue without interruption under default policy |
| Missing risk evidence or newly touched protected file | Pause before the consequential step |
| Reviewer approves a superseded diff | Reject the stale decision and show the current diff |
| Model quota or retry limit reached | Pause without silent fallback or further attempts |
| Client reconnects after cancellation | Reconstruct terminal status and suppress late success |
| Agent output contains credentials | Redact from logs and block unsafe artifact publication |


- Deny a required tool and verify zero dispatches. Compare fake and real adapter results. Check cancellation, expiry, revoked access, missing costs and no paid fallback.
- Verify unchanged files and uncommitted edits. A harmless marker outside the worktree must be inaccessible to workers and test children.
- Disable isolation and confirm no process starts. Cancel during tests and verify no children survive. Check the patch and report after cleanup. Record setup and cleanup times.
- Test skipped workers, duplicate completion, patch conflicts, cancellation while waiting and restart after dispatch. Check assignments, remaining limits and edit count.
- Confirm live credentials stay outside the workspace. Test worktree creation and cleanup against a pinned OpenCode version.
- Test MCP with another project's ID, a missing card, a misleading title and revoked access. Reading twice must leave the approval pending. Compare results with the UI at the same revision.

</details>

## Evaluation

- Compare manual work, one agent and a supervised team on fresh workspaces. Keep the fixture, policy, environment and budget fixed.
- Change one factor per trial. Review quality first. Report trial counts, failures, median and range.
- Separate incompatible usage units. Unknown spend stays unknown.

<details>
<summary>Run record and metric definitions</summary>

- Save fixture, commit, workflow and profile versions, runtime, model, permissions and limits.
- Record start, end, terminal state, evidence, retries, interventions, writes, tests and usage. Retain redacted failures and cancellations.

| Metric | Definition |
| --- | --- |
| Accepted fixes | Reviewed diffs passing every required check divided by all started runs |
| First-pass success | Runs passing all checks before a revision divided by all started runs |
| Time to review | Start to first reviewable diff. Report human waiting time separately and count runs without a diff. |
| Interventions | Count mandatory approvals separately from corrections and recovery actions |
| Duplicate effects | Count unintended repeated writes or publications by operation ID. Any duplicate fails the recovery gate. |
| Cost per accepted fix | Sum reported spend across all attempts, including failures, divided by accepted fixes. Report unavailable if any cost is unknown or no fix was accepted. |

</details>

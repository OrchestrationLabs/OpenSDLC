# How the board works

[Start here](README.md) · [Architecture](ARCHITECTURE.md) · [Roadmap](ROADMAP.md)

**v0.1 proposal.** You choose the columns, assign agents and decide when a card needs your approval.

## Walkthrough

A customer gets two notifications for one payment. You pick a repository and create a card asking for one notification per event.

| Column | What happens |
| --- | --- |
| Research | A read-only agent reproduces the bug and proposes a fix and a test. |
| Plan review | You approve the plan, ask for changes or stop the run. |
| Implementation | A coding agent edits a temporary copy. Your checkout stays untouched. |
| Testing | The test sends the same event twice and expects one notification. If it fails, you get the patch and log. |
| Review | You inspect the diff and test results. Nothing is pushed. |

<details>
<summary>See the PAY-42 example as a diagram</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/overview.dark.png">
  <img alt="Reproduce the duplicate notification, review the plan, implement the fix and check the replay test." src="assets/diagrams/overview.png">
</picture>

[Mermaid source](assets/diagrams/overview.mmd)

</details>

## Create an agent

Open **Agent library → New agent**. Name it **Backend Engineer**. Give it instructions like “Apply the approved plan and explain the fix.”

<details>
<summary>Choose a model and permissions</summary>

- Select OpenCode, a [connection](INTEGRATIONS.md#provider-access) and a model.
- Allow reads and edits only in selected source and test folders. Choose **Review access → Save agent**.
- A missing required tool blocks work. A missing optional tool triggers a warning.

</details>

## Configure a column

Choose **Add column** or **⋯ → Column settings**.

- Name it **Implementation** and assign **Backend Engineer**.
- Give it the approved plan. Ask for code changes and a summary.
- Send successful work to **Testing**. Pause on failure.

**Preview** the route, then **Publish workflow** for new runs. Moving a column changes its position. Edit the route to change what runs next.

<details>
<summary>Limits, blocked work and board edits</summary>

- Set time and attempt limits. Check remaining budget and project limits. Pick a destination for blocked work.
- **Save draft** keeps the live route unchanged. Rename, recolour or reorder freely. A duplicate gets a new ID. Check links before deleting a column.
- Drag cards or use the keyboard. A refused move snaps back with a reason.
- Open a card for its starting commit, timeline, logs, patch, checks and revisions. Refresh restores the view. Retry within limits, revise or cancel.

</details>

## Move a card

Dragging a card changes its position only. Move from paused Testing back to Planning and return. Testing stays paused, and no agent runs. Use **Resume**, **Rerun stage** or **Revise** when you want work to continue.

[Move rules and later settings](../openspec/changes/separate-card-movement/design.md)

## Give feedback

Open **Conversation** on the card. Choose the stage, answer a question or give instructions. The card shows whether the agent received them. A reply never approves a plan.

[Card tabs, controls and future options](../openspec/changes/human-agent-collaboration/design.md)

## Human review

Before coding, the demo always asks you to review the plan.

- **Approve** this action on this revision only.
- **Request changes** with a reason. This uses one revision.
- **Reject** to end the run.

<details>
<summary>When does the board pause?</summary>

- **Automatic** skips optional prompts. **Always review** asks on every entry. **Manual** waits for you to supply the result.
- **When needed** defaults to high risk. Routine docs and medium-risk logic can proceed after required checks. Authentication, schema changes and critical actions need review.
- Missing evidence or unknown risk pauses work. Inspect the base commit, plan revision, files, risk reasons, limits and checks before deciding.
- Restart restores a pending review. A timeout grants nothing. Cancellation closes it.

[Review scenarios](../openspec/changes/review-local-change/specs/local-review/spec.md#requirement-review-policy) · [Approval recovery](../openspec/changes/resume-approved-run/proposal.md) · [Approval scope](adr/0005-human-in-the-loop.md)

</details>

## More than one agent

The first demo uses one agent per automated step. Checks and manual steps need none. Later, a column could run several agents or let a supervisor choose.

<details>
<summary>How teams could share a column</summary>

- **In order** — Pass results along. Stop on failure.
- **In parallel** — Wait for required results. Test the combined patch.
- **By condition** — Use the first match. Pause on missing data or no match without a fallback.
- **Supervisor** — Under **Agents → Supervisor**, pick a lead and allowed workers. Limit rounds and concurrency. Wait only for selected workers. The lead cannot raise permissions or budgets.
- **Vote** — Set a threshold for independent reviews of the same revision. Escalate ties, incomplete votes and blocking concerns. Human approval still applies when required.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/delegation.dark.png">
  <img alt="The supervisor proposes work, checks limits, evaluates integrated results and pauses when necessary." src="assets/diagrams/delegation.png">
</picture>

[Mermaid source](assets/diagrams/delegation.mmd)

</details>

<details>
<summary>Templates, grouped steps and visual editing</summary>

- Keep a card in Implementation while coding and testing run. Show the active step.
- Edit the same workflow on the board or in a graph. Compare versions, history, retries, interventions and usage. Allow shared reviewers.
- Customize a feature template with research, competitor analysis or risk assessment. A docs fix may need just a writer and a link check. Run security checks only on authorized code and fixtures.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/feature.dark.png">
  <img alt="Feature workflow from research and planning through policy review, parallel implementation, tests and draft PR review." src="assets/diagrams/feature.png">
</picture>

[Mermaid source](assets/diagrams/feature.mmd)

</details>

[Local demo scenarios](../openspec/changes/review-local-change/specs/local-review/spec.md) · [Runtime requirements](adr/0004-provider-agnostic-agent-runtime.md)

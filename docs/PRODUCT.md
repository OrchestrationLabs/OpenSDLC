# How the board works

[Start here](README.md) · [Architecture](ARCHITECTURE.md) · [Roadmap](ROADMAP.md)

**Proposed** — Two [system columns](#system-columns) frame the board. Every other column represents one stage through v0.1. Assign an agent, a check or a human step. Open a card to see its conversation across all stages.

**Phase 0** — In Planning, a fake agent posts a plan and a question. Answer, then approve the revision separately. The card advances to Implementation and shows a simulated patch.

## Walkthrough

**Proposed · v0.1**

A customer gets two notifications for one payment. You pick a repository and create a card asking for one notification per event.

| Column | What happens |
| --- | --- |
| Backlog | Your card waits as New. Mark it ready, then start it. |
| Research | A read-only agent reproduces the bug. |
| Planning | An agent proposes a fix and test. On the card, approve the plan, request changes or stop. |
| Implementation | A coding agent edits a temporary copy. Your checkout stays untouched. |
| Testing | The test sends the same event twice and expects one notification. Inspect the diff and results here. Failures include the log. |
| Closed | The card rests here with its outcome, Completed. |

Download the screened `.patch` from the card. The UI shows the exact base commit to apply it against. Nothing is pushed.

<details>
<summary>See the PAY-42 example as a diagram</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/overview.dark.png">
  <img alt="Reproduce the duplicate notification, review the plan, implement the fix and check the replay test." src="assets/diagrams/overview.png">
</picture>

[Mermaid source](assets/diagrams/overview.mmd)

</details>

## System columns

**Proposed · v0.1** — The **Backlog** is always first and **Closed** always last. Both show a lock and the word **System**, a dashed border and no agent. You design the columns between them, which stand under the name and version of your workflow. System columns cannot be renamed, moved or deleted, and the lock says why.

[How they look and behave](../openspec/changes/add-backlog/design.md#how-system-columns-look)

## The backlog

**Proposed · v0.1** — The first column holds work that has not started. Add a card, set its priority and tags, and sort the list. No agent works here.

- **New** — Nobody has released the card. Say what you want, how to verify it, which repository it changes and which workflow to use.
- **Ready** — You read this version and released it. Changing any of those four returns it to New.
- **Start** — The card shows **Starting** for a moment and moves to the first stage. A card has one active run, so two people or agents cannot start it twice.

**Proposed · v0.2** — Work flows in and starts by itself, within limits you set.

- **Pull** — Turn it on for a board. Ready cards start by priority while a slot and budget are free. It stops after repeated failures and tells you why.
- **Import** — Choose a GitHub label. Its open issues arrive as New cards.
- **Triage** — A read-only agent suggests type, priority, size, duplicates and a workflow. You decide and release.

[Backlog rules](../openspec/changes/add-backlog/design.md) · [Pull, import and triage](../openspec/changes/pull-ready-work/design.md) · [Why a person releases each card](adr/0015-automatic-pull.md)

## Links between cards

**Proposed · v0.2** — Tell the board how cards relate, so that agents work in the right order.

- **Waits for** — *Show refunds on the page* starts only after *Add refunds to the API* is in the code.
- **Part of** — Split a goal like *Support refunds* into cards. It shows *2 of 5 done*. An agent can suggest the split, and you accept it.
- **Overlap** — The board warns when two cards will change the same files, or lets the second one wait.
- **Created from / Led to** — When work on one card leads to another, both show it. Each card also says who created it: you, an import or an agent whose suggestion you accepted. OpenSDLC fills this in by itself. It is history and changes no order.

An agent that finds a separate problem can suggest a new card. The card exists only after you accept it.

[Link rules](../openspec/changes/link-cards/design.md)

## Project knowledge

**Proposed · v0.2** — Write down what an agent cannot find in the code: conventions, decisions, terms, owners and lessons. Entries apply everywhere or to one project.

- **Edit** — Add, change or withdraw an entry. Earlier versions stay readable.
- **For** — Choose which agents receive it: everyone, or only planning, coding, testing or review agents. The [Chief](../openspec/changes/add-chief-of-staff/design.md) sees all of them.
- **Download** — Save all entries as one readable file.
- **Suggest** — An agent may suggest an entry after a mistake. Nothing applies until you accept it.
- **Trace** — Each run shows which entries it received. Withdraw a wrong one and see every run that used it.

An entry is advice. It never grants permission, lowers risk or replaces a check. [Knowledge rules](../openspec/changes/add-project-knowledge/design.md)

## Settings

**Proposed · v0.2** — One page per project and board shows what runs by itself. Anything that spends money, writes outside OpenSDLC or starts alone is off until you turn it on.

- **Adjust** — Reviews per column, risk limits, automatic pull, work limit, daily budget, import, triage, overlapping changes, knowledge and deployment.
- **Fixed** — No setting skips a denied path, a failed check, a required approval or the sandbox.

[All settings and defaults](../openspec/changes/add-settings/design.md#settings)

## Deploy

**Proposed · v0.4** — OpenSDLC can start your own pipeline for a merged change. Choose per environment.

- **Off** — The default.
- **Ask** — You press **Deploy**.
- **Automatic for low risk** — Low-risk changes start by themselves. Everything else asks you.

By default only small documentation changes are low risk. Automatic mode needs a record of harmless changes first. A failed pipeline turns automatic mode off. [Deployment rules](../openspec/changes/trigger-deployments/design.md)

## Create an agent

Open **Agent library → New agent**. Name it **Backend Engineer** and choose its kind of work, **Coding**. Give it instructions like “Apply the approved plan and explain the fix.”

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
- Drag or use the keyboard to preview a command. A refused command shows the reason.
- Open a card for its starting commit, timeline, logs, patch, checks and revisions. Refresh restores the view. Retry within limits, revise or cancel.

</details>

## Move a card

**Proposed** — To reread Planning, choose it in the card's conversation. The card stays in Testing. Dragging to a prior stage previews **Rerun** or **Revise from here** with **Cancel** selected. A drag alone never runs an agent. Only cards without active runs can be reordered. Renamed or removed columns stay marked **Retired** until their last pinned run ends. [Card statuses](../openspec/changes/project-board-from-runs/design.md#card-status)

[Command rules](../openspec/changes/project-board-from-runs/design.md) · [When results expire](../openspec/changes/reuse-stage-results/design.md)

## Give feedback

Open the card to read agent messages, answer questions and inspect plans, diffs and tests inline. Chat never approves work.

**Proposed · v0.1** — A card has one conversation. A heading marks each stage, and you can filter by stage. What waits for you stays in view above the text field, and one line always says who receives your message, such as **To: Coding agent · PAY-41**.

**Proposed · v0.1** — If the agent cannot take [live instructions](../openspec/changes/human-agent-collaboration/design.md), queue them for the next safe point in this attempt. If it ends, offer a revision.

## Human review

A **gate** is an exit condition of the current stage, shown on the card. The demo requires plan approval before leaving Planning. A **Manual** stage gets its own human-only column when a person must supply the result.

- **Approve** this action on this revision only.
- **Request changes** with a reason. This uses one revision.
- **Reject** to end the run.

<details>
<summary>When does the board pause?</summary>

- **Automatic** skips optional prompts. **Always review** asks before every exit.
- **When needed** defaults to high risk. Routine docs and medium-risk logic can proceed after required checks. Authentication, schema changes and critical actions need review.
- **Risk is not size.** Fixed questions rate how much damage a change could do and how likely a mistake is. Good tests never hide the damage, so [one line can be critical](../openspec/changes/classify-risk/design.md#one-file-any-level). The card shows why.
- [Risk rules](../openspec/changes/classify-risk/design.md) send high risk or missing evidence to the local operator’s review inbox. Inspect the base commit, plan revision, files, risk reasons, limits and checks before deciding.
- Restart restores a pending review. A timeout grants nothing. Cancellation closes it.

[Review scenarios](../openspec/changes/review-local-change/specs/local-review/spec.md#requirement-review-policy) · [Approval recovery](../openspec/changes/resume-approved-run/proposal.md) · [Approval scope](adr/0005-human-in-the-loop.md)

</details>

## More than one agent

**Proposed · v0.2** — The [Supervisor](adr/0010-supervisor-authority.md) uses fixed rules to watch for stalled runs, loops and spending across the board. It can propose a pause. The server decides.

**Proposed · v0.5** — The [Chief of staff](../openspec/changes/add-chief-of-staff/design.md) is one optional agent for the whole board. Ask what is stuck or what to do next. Ask it to tell another agent something, and it does. You see the exact text in the chat and on that card, as **From you, via Chief**. It cannot approve, start or deploy anything, and the Supervisor watches what it sends. You can always write to an agent directly.

- **In order** — Pass results along. Stop on failure.
- **In parallel** — Wait for required results. Test the combined patch.

<details>
<summary>Later options · Conditions in v0.3, Lead and voting in v0.5</summary>

- **By condition · v0.3** — Use the first match. Pause on missing data or no match without a fallback.
- **Lead** — Under **Agents → Lead**, pick a lead and allowed workers. Limit rounds and concurrency. Wait only for selected workers. The lead cannot raise permissions or budgets.
- **Vote** — Set a threshold for independent reviews of the same revision. Escalate ties, incomplete votes and blocking concerns. Human approval still applies when required.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/delegation.dark.png">
  <img alt="A Lead proposes workers inside one stage. OpenSDLC checks limits and results." src="assets/diagrams/delegation.png">
</picture>

[Mermaid source](assets/diagrams/delegation.mmd)

</details>

<details>
<summary>Parked ideas · Templates, grouped steps and visual editing</summary>

- **Idea** — Group multiple visible steps only after revisiting the one-stage rule in ADR 0007.
- Edit the same workflow on the board or in a graph. Compare versions, history, retries, interventions and usage. Allow shared reviewers.
- Customize a feature template with research, competitor analysis or risk assessment. A docs fix may need just a writer and a link check. Run security checks only on authorized code and fixtures.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/feature.dark.png">
  <img alt="Feature workflow from research and planning through policy review, parallel implementation, tests and draft PR review." src="assets/diagrams/feature.png">
</picture>

[Mermaid source](assets/diagrams/feature.mmd)

</details>

[Local demo scenarios](../openspec/changes/review-local-change/specs/local-review/spec.md) · [Runtime requirements](adr/0004-provider-agnostic-agent-runtime.md)

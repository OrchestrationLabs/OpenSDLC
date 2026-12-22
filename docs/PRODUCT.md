# How the board works

[Start here](README.md) · [Delivery plan](ROADMAP.md) · [Approval rules](adr/0005-human-in-the-loop.md) · [Runtime requirements](adr/0004-provider-agnostic-agent-runtime.md)

- **Proposed UI** — Use buttons, menus and forms. OpenSDLC saves the settings.
- **First release** — One agent per automated stage. Checks and manual steps need none.
- **Later** — Multiple agents, grouped stages, shared reviewers and a visual editor.

## Walkthrough

- **Research** — Add PAY-42. Give the research agent read-only access. “Deliver the same event twice. Send one notification.” Select a repository and record the commit.
- **Plan review** — Read the agent's proposed fix and regression test. Approve, request changes or reject.
- **Implementation** — Apply the approved plan in a separate workspace.
- **Testing** — Run the replay test. Keep the patch and log on failure. Retry within limits, revise or cancel.
- **Local review** — Inspect the actual changes and test report. Publishing needs a separate future decision. A person merges.

<details>
<summary>See the path for PAY-42</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/overview.dark.png">
  <img alt="Reproduce the duplicate notification, review the plan, implement the fix and check the replay test." src="assets/diagrams/overview.png">
</picture>

[Mermaid source](assets/diagrams/overview.mmd)

</details>

## Create an agent

- Open **Agent library → New agent**. Name it **Backend Engineer**.
- Select **OpenCode**, a [connection](INTEGRATIONS.md#provider-access) and a model.
- Enter instructions such as “Apply the approved plan and explain the fix.”
- Enable **Read files** and **Edit files**. Choose the permitted source and test folders.
- Select **Review access → Save agent**. A missing required tool blocks work. A missing optional tool shows a warning.

## Configure a column

- Select **+ Add column** or **⋯ → Column settings**. Name it **Implementation**.
- Choose **Agent task → One agent → Backend Engineer**.
- Select **Approved plan** as input. Request **Code changes** and **Summary**.
- Set **Human review → When needed → High risk**. The first demo still requires plan approval.
- Under **Limits**, set time and attempts. Show the effective project limits, remaining budget and reason for any pause.
- Choose **Testing** after success and **Pause for inspection** on failure.
- Choose a destination for blocked work. **Preview** the route. **Save draft** keeps the live board unchanged. **Publish workflow** applies it to new runs.

> **Preview** — After plan approval, Backend Engineer edits a temporary copy. Successful changes go to Testing. A failed check pauses the card.

**Board rules**

- Rename, recolour or reorder columns without changing the execution path. Edit the route separately.
- Duplicating a column creates new IDs. Confirm its links. Repair broken routes before removing a column.
- Check keyboard and drag moves on the server. Restore refused moves and explain why.
- Open a card for its timeline, logs, patch, checks and producer revisions. Refresh restores the same view.

## Human review

- **Automatic** skips optional prompts. **Always review** asks on every entry. **Manual** waits for a person to supply the result.
- **When needed** defaults to high risk. Routine docs and medium-risk logic can advance after required checks.
- Authentication, schema changes and critical actions need review. Unknown risk or missing evidence pauses work.
- Show the action, plan revision, base commit, relevant files, risk reasons, limits and evidence. Show the patch and tests for code review.
- **Approve** covers this action and revision only. **Request changes** records a reason and consumes a revision. **Reject** ends the run.
- A timeout grants nothing. Restart restores pending reviews. Cancellation closes them.

<details>
<summary>Review order and failure cases</summary>

- Apply the first matching rule. A blocked route sends work for inspection without bypassing the original check. Project restrictions win over column settings.
- Block forbidden actions. Pause uncertain execution, exhausted budgets and missing evidence.
- Route failed checks to inspection. Pause unknown risk. Wait for manual work or required review.
- Otherwise continue and record why. Low model confidence may add review but never remove it.
- A rejection ends the run. Keep the reason and history. If revisions run out, pause.
- Recheck privileges at approval. Show the recorded result on duplicate submission.

</details>

## More than one agent

| Later option | What the developer chooses |
| --- | --- |
| In order | Put the researcher before the reviewer. Pass each result to the next agent. Stop on failure. |
| In parallel | Run backend and frontend work separately. Wait for all required results and test the combined patch. |
| By condition | Match the first applicable rule. Pause on missing information or no match without a fallback. |
| Supervisor | Choose Tech Lead and the allowed workers. For PAY-42 it may assign only Backend Engineer. |
| Vote | Set an agreement threshold for independent reviews of the same revision. Escalate ties, incomplete votes and blocking concerns. |

- The supervisor may pick only listed workers. Wait for those it selected. It cannot grant permissions or override limits. A vote cannot replace mandatory human review.
- Under **Agents → Supervisor**, choose **Tech Lead** and tick the available workers. Set round and concurrency limits.
- Group steps later. Implementation can include coding and a replay check. Show the active step. Keep the card in the column until the check passes.
- Edit the same workflow through the board or graph. Compare versions, history, retries, interventions and usage.

<details>
<summary>Example feature template and supervisor flow</summary>

- Add research, competitor analysis and risk assessment when useful. A small documentation fix may need only a writer and a link check.
- Edit every template. Run security checks only on authorized code and test fixtures.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/feature.dark.png">
  <img alt="Feature workflow from research and planning through policy review, parallel implementation, tests and draft PR review." src="assets/diagrams/feature.png">
</picture>

[Mermaid source](assets/diagrams/feature.mmd)

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/delegation.dark.png">
  <img alt="The supervisor proposes work, checks limits, evaluates integrated results and pauses when necessary." src="assets/diagrams/delegation.png">
</picture>

[Mermaid source](assets/diagrams/delegation.mmd)

</details>

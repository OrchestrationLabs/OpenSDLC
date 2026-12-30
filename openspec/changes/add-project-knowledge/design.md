# Remember what a project has learned

## Entry

| Kind | Example |
| --- | --- |
| Convention | Amounts are whole cents, never decimals. |
| Decision | Refunds stay in the payments service, because the auditor asked for one place. |
| Term | A *settlement* is the bank transfer, not the payment. |
| Owner | Ask the billing team before changing an invoice number. |
| Lesson | The bank's test system answers late on Mondays. Retry instead of raising the timeout. |

- An entry has a kind, a title, a text of up to 500 characters, a scope, the agents it is for, optional paths, a source, a review date and a revision. The source names the person, or the card and run that led to it.
- The scope is **Everywhere** or one project. *Everywhere* means every project in this installation.
- **For** says which agents receive it: Everyone, Planning, Coding, Testing or Review. Choose one or more. Everyone is the default, because a reviewer who never sees a rule cannot check it.
- Every agent profile names its kind of work, and a column takes it from its agent. Do not match column names. They can change, and the entry would silently stop applying.
- Write down only what an agent cannot find in the code or the README. Do not describe the folder structure.
- What belongs to one repository, such as its build commands, stays in its own `AGENTS.md`. Do not copy it here.
- If a tool can check a rule, make it a [check](../define-checks-and-artifacts/design.md). A check stops a mistake, and an entry only asks.

## What an entry cannot do

- It is advice to an agent. It grants no permission, lowers no risk, replaces no check and approves nothing.
- It never holds a secret or personal data. Refuse text that the secret scan recognizes.
- A project entry may replace a company-wide one by naming it. A company-wide entry marked **Fixed** cannot be replaced.

## Choose entries for a run

- Fixed rules choose. No model, search index or embedding.
- First drop the entries that are not for this kind of agent. If a profile names no kind of work, send only entries for Everyone and say so.
- Send entries without paths to every stage. Send an entry with paths when the approved plan or the patch touches them. Before a plan exists, send only the title and paths of those entries.
- The default limit is 8,000 characters per assignment. Entries without paths may use half of it. Refuse to save one that would go over in any project, and show the longest entries.
- If the matching entries are still too long, send **Fixed** entries first, then project entries, then other company-wide ones, newer before older. The conversation names every entry that was left out.
- Pass entries as data with their source, separate from the instructions of the agent profile.
- A run keeps the entries as they were when it started. Each attempt records the IDs, revisions and hash of what it received, as [an input of that stage](../reuse-stage-results/design.md).
- A run reads only company-wide entries and those of its own project.
- The [Chief of staff](../add-chief-of-staff/design.md) may read entries for every kind of agent, but only company-wide ones and those of the projects on its board. The [Supervisor](../supervise-runs/design.md) follows fixed rules and reads none.
- **For** keeps an assignment short. It is not a secret: a person sees every entry.

## Suggest an entry

- Suggesting is off until the operator turns it on for a project. An agent may then return up to three typed suggestions with its result, for example after a person requested changes or a check failed and was fixed.
- A suggestion is untrusted, because the agent may have read text written by strangers. No run receives it before a person accepts it. Show its source run, and warn if that run read an imported issue.
- The inbox shows the suggestion beside similar entries. The person accepts, edits or rejects it. A rejected text is not suggested again.
- No agent can add, change, accept or withdraw an entry.

## Keep it true

- An entry has a review date, 180 days ahead by default. Fourteen days before it, the inbox asks whether the entry still holds. After the date, new runs no longer receive it, and the page says so.
- **Withdraw** a wrong entry at once. List every run that received it, so that a person can check those results. Active runs that received it pause and ask whether to continue or revise.
- Keep earlier revisions and withdrawn entries readable in the history.

## Download

- The operator downloads the entries of one project or all of them as one Markdown file, with kind, scope, For, paths, source, review date and revision. Withdrawn entries are left out unless the operator asks for them.
- Run the secret scan again before the download. Agents cannot download.

## Does it help?

One [study of context files](https://arxiv.org/html/2602.11988) found no clear gain in solved tasks and about 20% higher cost. So measure it instead of assuming it.

- Run the same cards with and without entries, following the [evaluation rules](../../../docs/ARCHITECTURE.md#evaluation). Compare accepted fixes, corrections by a person and cost.
- Keep the feature only if corrections drop or accepted fixes rise. If only the cost rises, lower the limit or remove it.

## Ownership

Projects owns the entries in PostgreSQL and offers them through its `Contracts`. Execution records what a run received. Files in a repository would not work here: company-wide entries belong to no single repository, and a coding agent could edit them.

**Parked idea** — Import such a file. Its entries would wait in the inbox like the suggestions of an agent.

**Parked idea** — Read from a team wiki or a context database such as [OpenViking](https://github.com/volcengine/OpenViking) through a read-only port. Its server is AGPL-3.0, which needs the owner's approval. The same rules would apply: chosen by a person, recorded per run and never written by an agent.

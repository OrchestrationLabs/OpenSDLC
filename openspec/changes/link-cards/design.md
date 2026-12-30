# Link cards that belong together

## Waits for

*Show refunds on the page* waits for *Add refunds to the API*.

- Both cards are on the same board. A card may wait for up to ten others. Refuse a link that closes a circle, and name the cards in it.
- **Completed is not enough.** The next agent starts from a commit, so the earlier change must be in that commit. The table says when the wait ends.

| The earlier card | The wait ends when |
| --- | --- |
| Changed code, and OpenSDLC opened its pull request | The merged commit is part of the commit that the next run starts from |
| Changed code, and a person applied the patch | The operator selects **Change is in** on the earlier card |
| Changed no code, such as research | It is Completed |
| Was rejected, cancelled or failed | It does not end by itself. The board asks whether to remove the link or run the earlier card again. |

- A waiting card can be Ready. It keeps that status and shows *Waits for PAY-41* as the reason. A link changes when work starts, not what was released, so it does not return the card to New.
- Automatic pull skips a waiting card and takes the next one. The header says how many ready cards wait.
- If an urgent card waits for a less urgent one, show it on both. The order stays with the operator.
- The operator may start a waiting card anyway. A preview names what is missing, with **Cancel** selected. Automatic pull never does this.
- Before a start, Boards asks Projects which changes are in the current starting commit. The run must then start from exactly that commit. Boards checks the links again in the transaction that accepts the start.
- A link added later does not stop a run that has started. The card shows it.
- A change that was merged and later reverted still counts as merged. The checks have to find that.

## Part of

*Support refunds* is a goal. Its cards are the API, the page and the e-mail.

- A **goal** is a card that groups others. It has no workflow, never becomes Ready and never runs. A card with a run cannot become a goal.
- One level only. A goal contains no other goal, a card belongs to at most one goal, and no card waits for a goal.
- The goal stays in the Backlog and shows *2 of 5 done* in place of a status. Count only Completed cards as done and name cancelled or failed ones separately.
- When none of its cards is open, the board asks the operator to close the goal. It then moves to Closed as Completed or Cancelled, as the operator decides.
- **Suggest a split** — On request, the read-only [triage agent](../pull-ready-work/design.md#triage) proposes up to ten cards with objective, verification and links. Nothing exists before the operator accepts it, whole or card by card. Accepted cards arrive as New, and each still needs its own release.

## Overlap

- After a plan is approved, compare its files with the plans and patches of other runs in the same repository whose change is not yet in the starting commit. Use the actual patch as soon as one exists.
- Show the other card and the shared files on both. The same file does not always mean a conflict, and different files can still clash. So this is a warning, not proof, and the [checks](../define-checks-and-artifacts/design.md) decide.
- The board setting **When changes overlap** has two choices. **Warn** is the default and lets both continue. **Wait** pauses the run whose plan was approved later, before its first edit.
- A paused run continues when the earlier change is in or its run has ended without one. If the starting commit has changed, offer a revised plan on the new commit. The old approval does not carry over.
- With **Wait**, only the plan approved later waits, so two runs never wait for each other. A run paused this way still counts towards the [work limit](../pull-ready-work/design.md#pull). The operator can continue it anyway.
- Files that almost every change touches, such as lock files, only warn.

## Created from

*Payments arrive twice* led to *Add a test for repeated events*. Later, somebody asks why the second card exists.

- A card records once who created it: the operator, an import with its issue, or an agent whose suggestion the operator accepted, with the run.
- A card made from another one shows **Created from** and names that card. The first card shows **Led to** and lists every card that came from it.
- This happens when the operator selects **New card from this** on a card or on a message in its conversation, or accepts a suggested split or a suggested card. The new card arrives as New and copies no approval, release or permission.
- An agent at work may find a separate problem, such as a bug outside its approved plan. It leaves that code alone and returns a typed suggestion with a title and a reason, up to three per run. The suggestion waits in the review inbox. Without a person's yes, no card exists, so agents cannot create work for each other.
- OpenSDLC writes it, and nobody edits it. It is history: it changes no order, blocks nothing and does not count towards a goal. For order, add **Waits for**.
- When the first card is deleted, the new one keeps its name as text without a link.

## Who may link

- Only the operator adds, accepts or removes a link. **Created from** is the exception, because OpenSDLC records it. Triage may suggest one. Imported text, such as *blocked by #12*, becomes a suggestion and never a link.
- Removing a link can let a card start. While pulling is on, say so before the removal.

## How links look

- A waiting card shows an icon and the words, not only a colour. Ready cards that can start stand above those that wait.
- The card panel lists **Waits for**, **Needed by**, **Part of**, **Overlaps with**, **Created from** and **Led to**. Each entry opens its card. Draw no lines across the board.
- Add a link by searching for a card, with the mouse or the keyboard. A screen reader says *Ready, waits for PAY-41*.

## Ownership

Boards owns the links and goals. Execution compares the files of plans and patches and reports an overlap as a run event. Projects answers whether a commit is part of the starting commit, through its `Contracts`.

**Parked ideas** — Links across boards or repositories, goals inside goals, and a graph of all links.

# Pull ready work automatically

## Pull

- Pulling is off until the operator turns it on for a board and sets a work limit and a daily budget. Start with a limit of one card.
- Fixed rules choose the next card: highest priority first, then backlog order. Skip a card that [waits for another](../link-cards/design.md#waits-for). No model chooses.
- Every pull uses the same [Start](../add-backlog/design.md#start) as a person. It skips no check and holds no extra permission.
- Every active run counts towards the limit, also one that waits for a person. This keeps reviews from piling up. The operator can raise the limit.
- [Reserve](#reserve) a slot and the workflow's cost limit before a start. Stop pulling when the rest of the daily budget cannot cover it, or when spending cannot be measured.
- Stop pulling after a set number of runs in a row fail or pause for an error. Show the reason. Only a person turns it on again.
- Turning it off stops new starts. Active runs continue, and each can be paused or cancelled as before.
- Look for work when a card becomes ready, a run ends or a limit changes. A durable scheduled message repeats the check, in case one of those was missed. Add no second scheduler.

## Reserve

- One row per board holds its used slots and the reserved and spent budget of the day. A pull locks this row, checks the switch, the limit, the budget and the card, and saves the reservation. All of it is one transaction with the [start](../add-backlog/design.md#start) of the card.
- Two triggers at the same moment therefore take turns, and the second sees what the first reserved. A start by a person uses the same row, so it counts at once.
- A refused or withdrawn start gives the slot and the money back. A run keeps both until it ends. Then its real cost replaces the reserved amount. If the real cost is unknown, count the whole amount. Money counts for the day on which the run started. Triage reserves its money in the same row.
- After a restart, settle every open reservation with Execution, as for a start without an answer. A reservation never expires by time alone.

## Import

- The operator chooses a repository and a label. Import only open issues with that label, read-only. The label says what to import. It releases nothing.
- Keep one card per issue, identified by repository and issue number. A repeated import updates that card.
- When the text changes before the start, the card returns to New. From **Starting** on, keep the text of the run and show that the issue changed. When the issue closes, mark the card and leave the decision to a person.
- Writing to GitHub, such as a label or a comment that says who works on it, needs a separate permission and comes later. Other tools cannot see our reservation until then.

## Triage

- Triage is an ordinary assignment behind the agent port, in the sandbox, with read access to the repository and no network, write or start tools.
- Issue text is untrusted, because strangers can write it. Pass it as data. Accept only the typed suggestion: type, priority, size, possible duplicates, [links](../link-cards/design.md#who-may-link) and a published workflow. Drop anything else.
- Show each suggestion beside the current value. A person accepts or changes it, and then releases the card. Triage may raise risk, never lower it.
- Triage each revision once, inside the daily budget. If it fails, the card stays New and can still be released by hand.

**Parked idea** — Let a rule release low-risk cards that a trusted person wrote. Decide it only with evidence from the [risk rules](../classify-risk/design.md). Never release imported text without a person.

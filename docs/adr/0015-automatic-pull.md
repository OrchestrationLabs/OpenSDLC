# Pull ready work without a person

**ADR 0015 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/pull-ready-work/tasks.md)

- **Decision** — Let the board start a card without a click, but only a revision that a person released. Fixed rules choose the card. Pulling is off by default and has a work limit, a daily budget and a stop after repeated failures. The unique active run per card prevents double work, whoever starts it. Tags and labels grant nothing.
- **Why** — Work should continue while a person reviews. A model that chooses its own work, or a label that starts it, would let issue text written by strangers spend money. Only the run decides who has a card, because a second lock could disagree with it. **Starting** on a card is not such a lock: it keeps the released text unchanged and the budget reserved until Execution answers.
- **Check** — Race two pulls, and a pull against a person. Replay a missed event and restart the host with a start unanswered. Verify one run per card, no start from a New card and no start past a limit. Import an issue that asks to be released and verify that it stays New.

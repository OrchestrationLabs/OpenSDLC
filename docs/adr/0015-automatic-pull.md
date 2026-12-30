# Pull ready work without a person

**ADR 0015 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/pull-ready-work/tasks.md)

*Pull* means that the board takes the next card from the backlog and starts it by itself. For example, you mark five cards **Ready** in the evening. The board works through them, one after the other, and you review the results in the morning.

- **Decision** — A person marks a card Ready, and only then may the board start it. The board takes the card with the highest priority. It is off until you turn it on. It stops at the number of cards that may run at once, at the daily budget, and after several failures in a row. A card can have only one active run, so two agents never work on the same card. A label or tag starts nothing.
- **Why** — Work goes on while you do something else. A person still decides what gets done, because an issue can contain text by strangers, and that text must not be able to spend your money. A started card first shows **Starting**. In that moment nobody can change its text, and its share of the budget is set aside.
- **Check** — Let two automatic starts, and an automatic start and a person, go for the same card at the same moment. Restart the app in the middle of a start. Each time the card must have one run. Verify that a card nobody marked Ready never starts, also when an imported issue asks for it, and that no limit is passed.

[How it works in detail](../../openspec/changes/pull-ready-work/design.md)

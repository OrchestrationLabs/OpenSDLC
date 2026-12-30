# Let a Chief of staff advise, not decide

**ADR 0018 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/add-chief-of-staff/tasks.md)

- **Decision** — Offer one optional model-based agent per board. It reads the board, answers, suggests and passes messages from the operator on to other agents. It can send only for a request the operator typed and to a card of that request. It decides nothing. The fixed-rule [Supervisor](0010-supervisor-authority.md) stays and checks its messages. Every card keeps its own conversation, so a person can also talk to its agent directly.
- **Why** — One place to ask saves opening every card. The Chief reads text from every card, also text by strangers, so a trick must not end in a decision. Confirming every message would be tiring, so limits outside the model, visible text and a second check with fixed rules take its place. A second model as auditor could fall for the same text. One chat for everything would mix the questions of many cards.
- **Check** — Plant an instruction in an imported issue and verify that no message leaves for a card the request did not name. Ask it to approve, start and deploy, and verify that nothing changes. Turn it off during active runs.

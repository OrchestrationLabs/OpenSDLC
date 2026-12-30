# Let a Chief of staff advise, not decide

**ADR 0018 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/add-chief-of-staff/tasks.md)

- **Decision** — Offer one optional model-based agent per board. It reads the board, answers, suggests and prepares messages to other agents. Only the operator sends them, and it decides nothing. The fixed-rule [Supervisor](0010-supervisor-authority.md) stays. Every card keeps its own conversation, so a person can also talk to its agent directly.
- **Why** — One place to ask saves opening every card. The Chief reads text from every card, also text by strangers, so a trick must end in bad advice and not in an action. One chat for everything would mix the questions of many cards.
- **Check** — Plant an instruction in an imported issue and verify that no message leaves. Ask it to approve, start and deploy, and verify that nothing changes. Turn it off during active runs.

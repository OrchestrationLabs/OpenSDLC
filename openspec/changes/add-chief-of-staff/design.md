# Talk to one Chief of staff for the board

## Three helpers

| | Chief of staff | [Supervisor](../supervise-runs/design.md) | [Lead](../../../docs/PRODUCT.md#more-than-one-agent) |
| --- | --- | --- | --- |
| Covers | The board | The board | One column |
| Is it a model? | Yes | No, fixed rules | Yes |
| Does | Answers, summarizes, suggests and prepares messages | Notices stuck runs, loops and spending, and proposes a pause | Divides the work of its stage |
| Without it | Everything still works | Stuck runs are still found by v0.1 | One agent does the stage |

The Supervisor stays, because it costs nothing, cannot be talked into anything and works when a model does not.

## What it does

- **Answers** questions such as *What is stuck?* or *What needs me today?* It names the cards, links them and says when it looked. It reads the current state for every answer and does not rely on what it said before.
- **Summarizes** what finished, what failed, what waits and what it cost. Numbers come from OpenSDLC and not from the model. It writes a summary only when the operator asks.
- **Suggests** which card to start next, when to [split a card](../link-cards/design.md#part-of) or which question to answer first. A suggestion opens the normal preview with **Cancel** selected.
- **Prepares a message.** *Tell the coder on PAY-41 to use PostgreSQL* shows the recipient, the card and the exact text. The operator selects **Send**. The model cannot send, so text in an issue cannot make it do so.

## Messages it prepares

- A sent message follows the normal [delivery](../human-agent-collaboration/design.md#message-delivery) and appears in the conversation of its card as **From you, via Chief**. The operator can edit it first.
- If the run or the recipient has changed since the preview, do not send. Show the new state.
- One message goes to one agent. Sending the same text to several cards is a later option.
- An agent's question and an approval stay on their card. The Chief links to them and cannot answer or decide them.

## What it cannot do

- It cannot approve, reject, release, start, move, pause or deploy anything, answer an agent, assign work, lower a risk, or change a budget, a setting or [project knowledge](../add-project-knowledge/design.md).
- It has read-only queries for its own board and no network, shell, repository or credential. OpenSDLC checks this outside the model.
- It reads redacted conversations. They can contain text by strangers, so treat what it says as advice and never as a decision.

## Panel

- The Chief and the cards share [one panel](../human-agent-collaboration/design.md#who-receives-a-message). Its line reads **To: Chief · Whole board**. Opening a card changes the line to that card, and the draft for the Chief stays with the Chief.
- Without a Chief, the panel shows only card conversations and does not advertise one.

## Cost

- It is off by default. Turning it on needs an agent profile and a daily budget of its own.
- It works only when asked. When its budget is used up or its provider is down, the panel says so, and the board goes on.
- Send it the state of the cards first and a conversation only when the question needs it.

## Ownership

Execution runs the Chief through the agent port, outside any run, and stores its chat. It reads cards through the `Contracts` of Boards.

**Parked ideas** — A daily summary at a set time, one message to several cards, and a Chief for several boards.

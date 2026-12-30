# Talk to one Chief of staff for the board

**Proposed · v0.5** · [Design](design.md) · [Scenarios](specs/chief-of-staff/spec.md) · [Decision](../../../docs/adr/0018-chief-of-staff.md) · [Tasks](tasks.md)

## Why

With ten cards at work, a person has to open each one to learn what is stuck, what needs an answer and what to do next.

## What Changes

- Add an optional agent for the whole board. It answers questions, writes summaries and suggests what to do next.
- Let it pass a message from the operator on to the agent of a card. Both places show the exact text.
- Let the Supervisor check those messages with fixed rules.
- Keep talking to an agent directly, in the conversation of its card.

## Capabilities

### New Capabilities

- `chief-of-staff` — Ask about the whole board and pass messages on.

## Impact

[Card conversation](../human-agent-collaboration/design.md) · [Supervisor](../supervise-runs/design.md) · [Settings](../add-settings/design.md) · [Roadmap](../../../docs/ROADMAP.md#later-milestones)

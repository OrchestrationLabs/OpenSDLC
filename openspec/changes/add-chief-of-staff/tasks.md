# Talk to one Chief of staff for the board

Requires the [card conversation](../human-agent-collaboration/tasks.md), the [OpenCode adapter](../integrate-opencode-runtime/tasks.md), [settings](../add-settings/tasks.md) and [operator authentication](../authenticate-local-operator/tasks.md).

- [ ] 1.1 Answer questions with a fake agent and read-only queries for one board. Test another board, an old state and a request for something forbidden.
- [ ] 1.2 Pass a message on. Test a duplicate delivery, a changed recipient, a request without a card, another card, a withdrawal and an issue that asks for a message.
- [ ] 1.3 Store each message with its request and let the [Supervisor](../supervise-runs/design.md) check them. Test a refused attempt and the hourly limit.
- [ ] 1.4 Add the Chief to the shared panel. Test drafts while switching between the Chief and cards. Use it with the keyboard, a screen reader and at 375 pixels.
- [ ] 1.5 Add the switch, the profile and the daily budget. Test that the board works while the Chief is off or out of budget.
- [ ] 1.6 After separate approval, try it with a live model on a board with ten cards. Compare its answers with the real state, and record cost and mistakes in [ADR 0018](../../../docs/adr/0018-chief-of-staff.md). Drop it if people still open every card.

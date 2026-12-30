# Pull ready work automatically

Requires the [Backlog](../add-backlog/tasks.md), [links between cards](../link-cards/tasks.md) 1.1 and 1.2, [isolation](../isolate-agent-workspaces/tasks.md), [recovery](../recover-interrupted-execution/tasks.md) and [risk rules](../classify-risk/tasks.md). Turn on no automatic pull for a live agent before all five are verified.

- [ ] 1.1 Pull with a fake agent. Test order, the work limit, two triggers at the same moment, races with a person, a missed event and a restart with an open [reservation](design.md#reserve).
- [ ] 1.2 Add the daily budget and the stop after repeated failures. Test exact limits, two pulls that together exceed the budget, money given back after a refused start and unknown spending. Show every reason on the board.
- [ ] 1.3 Import issues read-only behind a port, tested with recorded responses. Check the terms and rate limits of the GitHub API first.
- [ ] 1.4 Add triage with a fake, then with a live agent after separate approval. Include issues that try to give instructions.
- [ ] 1.5 Record evidence for [ADR 0015](../../../docs/adr/0015-automatic-pull.md): a night with pulling on, its cost, its failures and what stopped it.

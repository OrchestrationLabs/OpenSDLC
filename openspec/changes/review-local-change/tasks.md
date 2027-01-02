# Review one tested local change on the board

- [x] 1.1 Phase 0 — Connect one card and two fixed columns to the [local app](../bootstrap-local-stack/tasks.md). Run the [fake](../../specs/offline-agent/spec.md) and [thread](../human-agent-collaboration/tasks.md) together. Execution checks the approval before it builds a patch assignment. The decision names the planning stage run, which has one agent operation, and the exact plan revision. The plan text comes from the stored entry, never from the request. The operator can read an earlier stage without moving the card. The thread and the card show an agent that stops with an error. Limits refuse new work and drop nothing. v0.1 adds the evidence hash.
- [x] 1.2 Phase 0 exit — Demonstrate plan, question, answer, explicit approval and simulated patch without live dependencies. See the [evidence](#phase-0-evidence).
- [ ] 1.3 v0.1 — After [authentication](../authenticate-local-operator/tasks.md), bind one trusted repository. Add keyboard and drag controls, column and agent editors, saved routes and [command previews](../project-board-from-runs/tasks.md). Divide the [conversation](../human-agent-collaboration/design.md#proposed--one-conversation-per-card) by stage run ID, not by stage name, so that a repeated or renamed stage keeps its own part.
- [ ] 1.4 Add **Reject** and **Request changes** beside **Approve**. Request changes needs a reason, uses one revision and returns a new plan for its own approval. Connect persisted reviews, [risk rules](../classify-risk/tasks.md), inbox, feedback, retry and cancellation. Verify [result reuse](../reuse-stage-results/tasks.md).
- [ ] 1.5 After [recovery](../recover-interrupted-execution/tasks.md) and isolation pass, verify [check evidence](../define-checks-and-artifacts/tasks.md), download the .patch and verify it against the displayed base commit in a clean fixture. Record [scenario evidence](specs/local-review/spec.md) from a clean checkout without publishing.
- [ ] 1.6 Before a live agent's text reaches an approval, limit the size of a plan, a question and a patch, and how many of them one stage takes. Show invisible and text-direction characters as visible codes, so that the operator approves what the agent will read. Send a Content Security Policy with the UI.

## Phase 0 evidence

- **Offline test** — `PlanApprovalEndpointTests` runs question, answer, approval and patch over HTTP with the fake agent. `LoadedRun.test.tsx` covers the page.
- **Browser walkthrough** — 29 December 2026, real API and UI, fake agent, keyboard for each command.
  1. Started a run. The card stood in Planning with **Needs input**.
  2. Answered the question. Revision 2 arrived and the card showed **Needs approval**.
  3. Wrote `approved` as a note. The card stayed in Planning and no patch came.
  4. Pressed **Approve revision 2**. The card moved to Implementation, the simulated patch appeared and focus went to the new conversation.
  5. Opened Planning again. The card stayed in Implementation.
  6. In a second run, changed the request to name revision 1. The API refused it, the page showed the reason and the card stayed. The next press approved revision 2.
- **After the restyle** — Repeated steps 1, 2 and 4 in the browser, in the dark variant. Checked the light variant and a screen 375 pixels wide by eye.
- **Not walked in the browser** — An agent that stops with an error. Tests cover it, because the fake never fails.

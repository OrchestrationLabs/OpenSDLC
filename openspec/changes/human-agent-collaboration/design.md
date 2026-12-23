# Give feedback from the card

## Card panel

| Tab | What the developer sees |
| --- | --- |
| Overview | Requirements, acceptance criteria, board position and actual progress |
| Conversation | Card history filtered by run, stage or agent, including pending questions |
| Plan | Proposed revisions and review actions |
| Changes | Local diff and checks |
| Artifacts | Reports, research and supporting files |
| Activity | Decisions, execution events, redacted logs, limits and usage |

## Asking a question

A planning agent asks whether it may add Redis. The developer replies “Use PostgreSQL instead.” Save the reply against that planning attempt. Show the revised plan for separate approval.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/clarification.dark.png">
  <img alt="A required question waits for a verified reply. The revised plan requires its own approval." src="../../../docs/assets/diagrams/clarification.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/clarification.mmd)

## Message delivery

- OpenSDLC stores redacted history and controls who can read and reply. Record message ID, author, time, card, run, stage, attempt, recipient, type, scope and related question or artifact revision. OpenCode handles the runtime session where supported.
- Default to the active stage and show its name before sending. Moving a card never retargets a message. Keep prior attempts readable. A note is context only. A revision request explicitly changes inputs.
- For a required question, persist the question and Elsa wait before notifying the card and review inbox. Verify the responder, pending question and expected revision. Save the answer and resume request atomically. Use the [outbox](../recover-interrupted-execution/design.md#dispatch) and preserve any independent pause or approval.
- **Give instructions** sends to a supported live session or queues for the next safe point in the same attempt. Show queued, delivered, failed or uncertain status. Check acknowledgement before retrying. Offer a new revision if the target has ended.
- **Pause** stops new scheduling. Show “Pausing” until the worker confirms a safe stop. If unsupported, explain the limit and wait for a boundary. **Resume** rechecks blockers. **Cancel** closes questions, stops scheduling and requests worker shutdown. **Retry** requires a safe, reconciled failure and remaining budget.
- Use [review actions](../../../docs/PRODUCT.md#human-review) for approval, rejection and revision. Never interpret chat text as permission to publish, spend, change tools or approve work.

## Later options

**Column settings → Human interaction** extends the existing review rules. Project policy takes precedence. The v0.1 Reject action ends the run. Future alternate routes require explicit configuration and cannot grant approval.

| Setting | Choices |
| --- | --- |
| Before | Automatic, require input or require approval |
| During | Allow questions, pause on uncertainty or escalate |
| After | Automatic, always review or conditional review at low, medium, high or critical risk |
| Reviewer | Creator, specific person or team |
| Feedback recipient | Current agent, named agent or supervisor |
| Rejection | End the run, offer revision or request a return to a previous stage |
| Revision limit | Bound corrections and pause when exhausted |
| Timeout | Wait, notify, escalate or cancel. Never auto-approve. |

- **Structured input** — Offer choices, an Other field and optional instructions. Validate the response before submission.
- **Inline feedback** — Attach comments to a plan paragraph or diff line and revision. Resolve threads explicitly. Mark outdated anchors on replacement.
- **Mentions** — Default to the configured supervisor, otherwise the current agent. Allow `@BackendEngineer`, `@Supervisor` or `@all` within the authorized assignment list. Preview recipients. Block ambiguous targets.
- **Scope** — Choose agent, stage or card. Only an authorized user can explicitly confirm a project memory or profile update. Show affected future runs, record the change and preserve pinned runs. Keep [project memory](../../../docs/INTEGRATIONS.md#agent-access-and-memory) opt-in.

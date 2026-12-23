# Give feedback from the card

## Proposed · One thread per stage

Open the current stage by default. Display one ordered timeline per run and stage, with attempt and revision markers. Switch stages to inspect history without moving the card. Show requirements and status in the header. Plan, Changes, Artifacts and Activity are filters on this stream. Open evidence inline.

| Message type | Inline content |
| --- | --- |
| Working | Fixed activity code only (`writing` or `running_tool`). No agent text, tool names or arguments. Clear on completion, failure or cancellation. |
| Agent output | Complete, redacted response |
| Question | Question ID, prompt, blocking flag, answer and resolution state |
| Note | Human context, with no execution effect |
| Instruction | Target attempt, requested change and delivery status |
| Revision request | Reason and exact revision to replace |
| Artifact reference | Immutable plan, diff or check report with hash and preview |
| Decision record | Read-only receipt for a separate authorized review command |

**Proposed delivery** — Subscribe to [run events](../review-local-change/design.md#api-and-events) with SSE. Order and deduplicate by run sequence before filtering by stage. Keep the viewport on historical threads when new events arrive. Approve, Reject and Request changes are separate controls outside the composer.

## Asking a question

A planning agent asks whether it may add Redis. The developer replies “Use PostgreSQL instead.” Save the reply against that planning attempt. Show the revised plan for separate approval.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/clarification.dark.png">
  <img alt="Planning waits for an answer and separate approval before Implementation returns a fake patch." src="../../../docs/assets/diagrams/clarification.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/clarification.mmd)

## Message delivery

- OpenSDLC stores redacted history and controls who can read and reply. Record message ID, author, time, card, run, stage, attempt, recipient, type, scope and related question or artifact revision. OpenCode handles the runtime session where supported.
- Default to the active stage and show its name before sending. Selecting history never retargets a message. Show older attempts read-only. Keep prior attempts readable. A note is context only. A revision request explicitly changes inputs.
- For a required question, persist the question and engine wait before notifying the card and review inbox. Verify the responder, pending question and expected revision. Save the answer and resume request atomically. For v0.1 use [durable delivery](../recover-interrupted-execution/design.md#dispatch) and preserve any independent pause or approval.
- **Give instructions** sends to a supported live session or queues for the next safe point in the same attempt. Show queued, delivered, failed or uncertain status. Check acknowledgement before retrying. Offer a new revision if the target has ended.
- **Pause** stops new scheduling. Show “Pausing” until the worker confirms a safe stop. If unsupported, explain the limit and wait for a boundary. **Resume** rechecks blockers. **Cancel** closes questions, stops scheduling and requests worker shutdown. **Retry** requires a safe, reconciled failure and remaining budget.
- Use [review actions](../../../docs/PRODUCT.md#human-review) for approval, rejection and revision. Never interpret chat text as permission to publish, spend, change tools or approve work.

## Later options

**Parked ideas** — **Column settings → Human interaction** extends the existing review rules. Project policy takes precedence. The v0.1 Reject action ends the run. Future alternate routes require explicit configuration and cannot grant approval.

| Setting | Choices |
| --- | --- |
| Before | Automatic, require input or require approval |
| During | Allow questions, pause on uncertainty or escalate |
| After | Automatic, always review or conditional review at low, medium, high or critical risk |
| Reviewer | Creator, specific person or team |
| Feedback recipient | Current agent, named agent or in-stage Lead |
| Rejection | End the run, offer revision or request a return to a previous stage |
| Revision limit | Bound corrections and pause when exhausted |
| Timeout | Wait, notify, escalate or cancel. Never auto-approve. |

- **Structured input** — Offer choices, an Other field and optional instructions. Validate the response before submission.
- **Inline feedback** — Attach comments to a plan paragraph or diff line and revision. Resolve threads explicitly. Mark outdated anchors on replacement.
- **Mentions** — Default to the configured Lead, otherwise the current agent. Allow `@BackendEngineer`, `@Lead` or `@all` within the authorized assignment list. Preview recipients. Block ambiguous targets.
- **Scope** — Choose agent, stage or card. Only an authorized user can explicitly confirm a project memory or profile update. Show affected future runs, record the change and preserve pinned runs. Keep [project memory](../../../docs/INTEGRATIONS.md#agent-access-and-memory) opt-in.

# Give feedback from the card

## Proposed · One conversation per card

Phase 0 shows one stage at a time. v0.1 replaces that with one ordered timeline for the whole card, so nobody has to know which column holds a message.

- **Divide it by stage.** A heading marks where each stage starts, with its name, agent and result. Attempts and revisions have smaller markers. A rerun adds a new part at the end and never rewrites an earlier one.
- **Filter it.** Choose a stage, or Plan, Changes, Artifacts and Activity. A filter hides entries. It never moves the card or changes who receives a message. Selecting an earlier stage on the board opens the conversation at that part.
- **Keep what waits for the person in view.** The open question or approval stays above the text field, also while someone reads older entries. Do not scroll away from what is being read. Show **New messages** instead.
- **Fold what is over.** A finished stage shows its result in one line and opens on demand.
- **Merge only the view.** Each agent has its own session and receives only the [accepted results](../../../docs/ARCHITECTURE.md#workflow-rules) of earlier stages, never this timeline.

## Who receives a message

- One line above the text field names the recipient and the card, such as **To: Coding agent · PAY-41**. The default is the agent of the current stage. When several agents work there, the operator chooses one.
- Without an agent at work, the line says **Note on PAY-41**, and the text has no effect on the run.
- A draft belongs to its recipient. When the recipient changes or the stage ends, keep the text and ask before it goes to someone else.
- From v0.5 the same panel also holds the chat with the [Chief of staff](../add-chief-of-staff/design.md). Build the line for that from the start.
- The stage headings are real headings, and every filter and the recipient work with the keyboard. A screen reader hears the recipient when the text field takes the focus. On a phone the panel fills the screen.

## Message types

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

**Proposed delivery** — Subscribe to [run events](../review-local-change/design.md#api-and-events) with SSE. Order and deduplicate by run sequence before filtering. Approve, Reject and Request changes are separate controls outside the composer.

## Asking a question

A planning agent asks whether it may add Redis. The developer replies “Use PostgreSQL instead.” Save the reply against that planning attempt. Show the revised plan for separate approval.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/clarification.dark.png">
  <img alt="Planning waits for an answer and separate approval before Implementation returns a fake patch." src="../../../docs/assets/diagrams/clarification.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/clarification.mmd)

## Message delivery

- OpenSDLC stores redacted history and controls who can read and reply. Record message ID, author, time, card, run, stage, attempt, recipient, type, scope and related question or artifact revision. OpenCode handles the runtime session where supported.
- Reading or filtering history never changes the [recipient](#who-receives-a-message). Keep earlier attempts readable and read-only. A note is context only. A revision request explicitly changes inputs.
- For a required question, persist the question and its wait before notifying the card and review inbox. Verify the responder, pending question and expected revision. Save the answer and resume request atomically. For v0.1 use [durable delivery](../recover-interrupted-execution/design.md#dispatch) and preserve any independent pause or approval.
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
| Feedback recipient | Current agent, named agent or in-stage Lead |
| Rejection | End the run, offer revision or request a return to a previous stage |
| Revision limit | Bound corrections and pause when exhausted |
| Timeout | Wait, notify, escalate or cancel. Never auto-approve. |

- **Structured input** — Offer choices, an Other field and optional instructions. Validate the response before submission.
- **Inline feedback** — Attach comments to a plan paragraph or diff line and revision. Resolve threads explicitly. Mark outdated anchors on replacement.
- **Mentions** — Default to the configured Lead, otherwise the current agent. Allow `@BackendEngineer`, `@Lead` or `@all` within the authorized assignment list. Preview recipients. Block ambiguous targets.
- **Scope** — Choose agent, stage or card. Only an authorized user can explicitly confirm a [project knowledge](../add-project-knowledge/design.md) or profile update. Show affected future runs, record the change and preserve pinned runs.

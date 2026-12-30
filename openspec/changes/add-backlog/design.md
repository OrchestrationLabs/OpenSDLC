# Collect work in a backlog

## System columns

| | Backlog | Workflow columns | Closed |
| --- | --- | --- | --- |
| Place | Always first | In the order of the workflow | Always last |
| Holds | Cards without a run | Cards with an active run | Cards whose run ended |
| Who works here | People release and order cards | The agent, check or person of the stage | Nobody |
| Can be edited | No | Name, colour, order, agent, rules | No |

- A system column is not a stage. No workflow publishes it, no agent can be assigned to it, and it cannot be renamed, moved or deleted.
- A card stays in the Backlog until its first run exists. From then on [the run decides its column](../project-board-from-runs/design.md). When the run ends, the card moves to Closed with its outcome: Completed, Rejected, Cancelled or Failed. It keeps its last stage and full history. A confirmed rerun brings it back to the stage of the new attempt.
- Sort backlog cards freely. Sorting starts nothing.

## How system columns look

- **Recognize them at a glance.** Show a lock icon and the word **System** in the header, a flat neutral background and a dashed border. Workflow columns have a solid border, their own colour and the name of the agent. Never tell them apart by colour alone.
- **Show the boundary.** Leave a wider gap on both sides of the workflow and label the group with its name and version, such as **Bug fix · v3**. Keep the Backlog in place while the workflow scrolls sideways.
- **Say what happens here.** Under the title the Backlog reads *Add work and release it. Agents start here only after you say Ready.* Closed reads *Work that ended. Nothing runs here.*
- **Explain what is missing.** The column menu lists only what works, such as **Add card**, **Import** and **Automatic pull**. Selecting the lock explains why the column cannot be edited. Do not show a disabled action without its reason.
- **Tell New from Ready.** Each has its own icon and word. Ready cards stand first, and with automatic pull the top one says **Next**. A line in the header shows the state of the pull, such as *Automatic pull off* or *Limit reached, 1 of 1*.
- **Keep Closed quiet.** It starts collapsed with the number of cards. Expanded, it filters by outcome, and failed cards are not shown as successful.
- **Retired is something else.** A [retired column](../project-board-from-runs/design.md#mixed-versions) belongs to an older workflow version and keeps its own label.
- **In the workflow editor** both system columns stand locked at the ends of the route, so that it is clear where cards come from and go.
- **Keyboard and screen reader.** The name is read as *Backlog, system column, 4 cards, 2 ready*. On a phone the columns become tabs, with the same icon and word.

## Card

- Boards owns the card: objective, how to verify it, repository, workflow, type, priority, tags and order. Execution owns the run and refers to the card by ID.
- **New** is a card that nobody has released. **Ready** means that a person has read this revision and released it for work. A card needs an objective, a way to verify it, a repository and a published workflow before it can be ready.
- Any change to those four returns a ready card to New, because the person released the earlier text. Priority, tags and order change nothing.
- Tags help people find and filter cards. No tag grants permission, lowers risk or reserves work.

## Start

- Start takes the card ID, the ready revision and a command ID. In one transaction Boards checks that this revision is still ready, marks the card **Starting**, and saves the command for Execution with the ID of the new run. A second request therefore learns which run has the card, even before that run exists.
- The command carries the text of that revision, so the run cannot get a later one. While the card is Starting, usually for a moment, nobody can change its text or return it to New. The card says why, with its own icon and word like New and Ready.
- Execution allows [one active run per card](../review-local-change/design.md#api-and-events) with a unique constraint in PostgreSQL. That constraint prevents double work, whoever asks. A status that a client read earlier does not.
- No transaction spans the two modules. If the run is refused, the card is ready again with the reason. If the answer is lost, a retry with the same command ID returns the same run.
- If no answer comes, Boards asks Execution to withdraw the command. Execution returns the run when it exists. Otherwise it records the command as withdrawn, so that a late delivery starts nothing, and the card is ready again. Never release a card because time has passed.
- Boards moves the card when it receives the run's first event.
- Dragging a ready card to the first stage previews Start with Cancel selected, like [every other drag](../../../docs/adr/0007-board-projection.md). Dragging it to a later stage is refused.

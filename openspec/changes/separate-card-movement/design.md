# Move cards without running agents

## Example

Testing is paused. Move the card to Planning. Show **Planning · Completed** and **Testing · Paused** together. Move back and the same test attempt is still paused. Only **Resume** continues it.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/card-movement.dark.png">
  <img alt="Only explicit execution commands reach the execution path. A safe move saves the board position." src="../../../docs/assets/diagrams/card-movement.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/card-movement.mmd)

## Ownership

- Boards stores `WorkItem.currentColumn` and a position revision. Execution stores `WorkflowRun.activeStage` and status. Each `StageExecution` records attempts, effective inputs, outputs and revisions.
- A column is a board location. A stage is work, a check or a human decision. A column can group stages later. Show the selected stage explicitly when more than one exists.
- Validate a move against the latest run state, permissions and allowed destinations in the same transaction. Use a command ID and expected revision. A position event never schedules an assignment.
- Workflow progress can update the board. A manual move never rewinds Elsa, spends budget, resolves a wait or changes the evidence revision. A completed-looking column cannot grant completion.

## Card actions

| Action | Effect |
| --- | --- |
| Move only | Default for manual moves in either direction. Keep the existing results and run. |
| Resume | Continue the paused attempt once its blockers clear. Recheck permissions and inputs. |
| Rerun stage | Confirm the selected stage and cost limits. Create one new attempt even if its old result was valid. |
| Revise | Send [feedback](../human-agent-collaboration/design.md) for a specific revision. Retain the original and request a replacement within limits. |
| Restart from here · later | Preview and rerun the selected stage and its dependants in order, respecting every gate. |
| Restart workflow · later | Start a new run only after the old one stops. Preserve history. |

Offer these actions in the card menu. When a choice is needed, show the prior result, what will change, affected stages and **Cancel**. Default to **Move only**. Never preselect a paid action.

## Reuse and invalidation

- Compare the actual inputs used by each stage. Include relevant requirements, acceptance criteria, base commit, effective agent instructions, configuration and input artifact hashes. Keep existing runs on their saved versions. Reuse applies to successful results in the same run, never to an approval for another revision.
- Ignore position, unrelated comments and titles unless actually consumed as inputs. Treat missing provenance as unknown. Recheck current policy even for a matching result.
- Keep old results visible. Block dependent work during a revision. Mark affected results outdated when their inputs change and revoke approvals tied to superseded evidence. Reject late completions for an older revision.
- For example, changing the patch invalidates tests, security checks and the review that depends on them. Research and the unchanged plan remain valid. A replacement needs its own approval where required.

## Later column settings

Under **Column settings → Execution**, show defaults and preview the consequences. These settings apply to workflow transitions or a confirmed execution action. A plain move always stays free of side effects.

| Event | Options |
| --- | --- |
| First workflow entry | Automatic, manual or conditional |
| Re-entry | Reuse valid output, always rerun or ask |
| Backward drag | Move only, ask or offer revision with confirmation |
| Changed inputs | Mark outdated, ask or automatically rerun eligible dependants |
| Active work | Block the move, offer pause or allow work to continue visibly in the background |
| Failure | Bounded retry, pause or escalate |

Project restrictions, required approvals and budgets always win. Explore branching separately from restarting an existing run.

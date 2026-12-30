# Project run state onto the board

## Proposed · One location

Testing is paused. Open the card and select Planning to read its plan. The card stays in Testing with one status, Paused. Selecting history never changes the run.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/project-board-from-runs.dark.png">
  <img alt="A drag proposes a command. Cancel leaves the run untouched. Confirmation goes through policy." src="../../../docs/assets/diagrams/project-board-from-runs.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/project-board-from-runs.mmd)

## Proposed · Board projection

- Each published column maps to exactly one stage in v0.1. Boards consumes ordered run events and maps each stage ID to its pinned column. Ignore duplicates and replay gaps. There is no independent current-column write.
- With no active run, reorder within the list freely. Never use sorting to assign a different stage. Ended cards move to [Closed](../add-backlog/design.md#system-columns) and keep their last stage in history. Unstarted cards sit in the [Backlog](../add-backlog/design.md), which is not a stage.
- Cross-column drag or keyboard action on a run opens a preview for an eligible target. Show the prior result, affected stages, limits and possible cost. Default to **Cancel**. Escape, closing or cancelling sends no command.
- **Rerun from here** or **Revise from here** targets a previously reached stage. Confirmation creates a new stage run and its first attempt. Only the normal route can advance beyond it. Block skips, unresolved writes and unsafe active edits. A pending review cannot be bypassed.
- Confirm with a command ID, expected run revision and target stage. Check permission, safety, policy and budget. The run saga atomically compares the expected revision with its current run revision before applying the command. The board projection can lag and cannot authorize a transition. Repeated delivery returns the recorded outcome. If progress wins the race, discard the preview and show the latest run. Only committed events reposition the card.

## Card status

Show exactly one label. Before start use **New** or **Ready** from the [Backlog](../add-backlog/design.md#card). After start use the latest run state. Terminal outcomes are **Completed**, **Rejected**, **Cancelled** or **Failed**. During work use the first applicable row.

| Condition | Status |
| --- | --- |
| Stop requested | Cancelling |
| Pause requested | Pausing |
| Suspended, timed out, stuck, undeliverable or awaiting reconciliation | Paused |
| Question or Manual result due | Needs input |
| Exit approval due | Needs approval |
| Waiting for dispatch | Queued |
| Work underway | Running |

A gate waiting for approval stays in its stage. Show risk and other blockers as reasons. For example, `waiting_for_approval` maps to **Needs approval**.

## Mixed versions

Share unchanged columns by stable ID. For a rename or removal keep the old column marked **Retired · v2** while any active run pins that version. Only runs on the old version can enter it. New runs follow v3. After the last v2 run ends, remove the retired column and keep its cards and original labels in history.

## Card actions

| Action | Effect |
| --- | --- |
| Resume | Continue the paused attempt once its blockers clear. Recheck permissions and inputs. |
| Rerun from here | Confirm the selected stage and cost limits. Create one new attempt even if its old result was valid. |
| Revise from here | Send [feedback](../human-agent-collaboration/design.md) for a specific revision. Retain the original and request a replacement within limits. |
| Restart from here · later | Preview and rerun the selected stage and its dependants in order, respecting every gate. |
| Restart workflow · later | Start a new run only after the old one stops. Preserve history. |

[Reuse and invalidation](../reuse-stage-results/design.md) applies to all execution paths.

## Later column settings

**Idea** — Configure first workflow entry (automatic, manual or conditional), re-entry (reuse, ask or rerun), stale output (mark or selectively rerun) and failures (retry, pause or escalate). Offer an explicit pause before revising active work. Explore branching separately. No setting makes a drag execute work.

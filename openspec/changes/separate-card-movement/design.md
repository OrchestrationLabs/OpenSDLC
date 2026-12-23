# Move cards without running agents

## Decided · One location

Testing is paused. Open the card and select Planning to read its plan. The card stays in Testing with one status, Paused. Selecting history never changes the run.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../../../docs/assets/diagrams/card-movement.dark.png">
  <img alt="A drag proposes a command. Cancel leaves the run untouched. Confirmation goes through policy." src="../../../docs/assets/diagrams/card-movement.png">
</picture>

[Mermaid source](../../../docs/assets/diagrams/card-movement.mmd)

## Proposed · Board projection

- Each published column maps to exactly one stage in v0.1. Execution owns the run, current stage run and status. Boards maps its stage ID to the pinned column. There is no independent current-column write.
- With no active run, reorder within the list freely. Never use sorting to assign a different stage. A completed run keeps its final stage. Unstarted cards have a starting column.
- Cross-column drag or keyboard action on a run opens a preview for an eligible target. Show the prior result, affected stages, limits and possible cost. Default to **Cancel**. Escape, closing or cancelling sends no command.
- **Rerun from here** or **Revise from here** targets a previously reached stage. Confirmation creates a new stage run and its first attempt. Only the normal route can advance beyond it. Block skips, unresolved writes and unsafe active edits. A pending review cannot be bypassed.
- Confirm with a command ID, expected run revision and target stage. Check permission, safety, policy, budget and revision atomically. Repeated delivery returns the recorded outcome. If progress wins the race, discard the preview and show the latest run. Only committed events reposition the card.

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

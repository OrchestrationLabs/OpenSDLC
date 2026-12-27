# Resume an approved run once

**v0.1 proposal** · [Scenarios](specs/approval-recovery/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

A card is waiting for plan approval when the host restarts. Two clicks on Approve could start two agents editing the same code.

## What Changes

- Evaluate Wolverine with one generic run saga, and Temporal only on a failed gate. Execute user-defined routes in the saga.
- Bound every wait and pause work the runtime cannot finish.
- Restore the saved review and original workflow after restart.
- Reject stale decisions and start one assignment for a valid approval, even with concurrent requests.

## Capabilities

### New Capabilities

- `approval-recovery` — Resume a saved review once.

## Impact

Test the [v0.1 workflow](../../../docs/ROADMAP.md#v01) with a fake agent. Live OpenCode recovery, board UI and publishing are separate work.

# Resume an approved run once

**Phase 0 proposal** · [Scenarios](specs/approval-recovery/spec.md) · [Design](design.md) · [Tasks](tasks.md)

## Why

PAY-42 is waiting for plan approval when the host restarts. Two clicks on Approve could start two agents editing the same code.

## What Changes

- Restore the saved review and original workflow after restart.
- Reject stale decisions and start one assignment for a valid approval, even with concurrent requests.

## Capabilities

### New Capabilities

- `approval-recovery` — Resume a saved review once.

## Impact

Test the [Phase 0 workflow](../../../docs/ROADMAP.md#phase-0) with a fake agent. Live OpenCode recovery, board UI and publishing are separate work.

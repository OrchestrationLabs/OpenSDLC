# What exactly does a person approve?

**ADR 0005 · Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

**An approval covers one action on the evidence the reviewer saw.**

## The problem

A developer approves plan v2 for PAY-42. The agent later edits an authentication file. The original decision allowed work to begin on v2. It grants no permission to publish the new patch.

## How it would work

Show the proposed action and relevant evidence. Record the reviewer, run, stage attempt, action, base commit, plan or diff revision, evidence hashes and policy revision. Check the reviewer’s permissions and current restrictions before continuing.

When evidence changes, invalidate dependent approvals and show what changed. A repeated click on an already resolved request cannot start another attempt. The first demo always pauses for plan review and disables publishing.

| Situation | Outcome |
| --- | --- |
| Routine documentation change with required checks passing | Advance if the configured policy allows it. |
| Missing evidence or unknown risk | Pause and explain what is missing. |
| Sensitive change | Ask an authorized person to review the current revision. |
| Forbidden action | Block it even when a reviewer wants to proceed. |

## What we give up

Reviewing every move would interrupt routine tasks. Letting a model grant itself permission would make a security decision depend on untrusted input. Binding approvals to evidence sometimes means reviewing a revision twice. Highlighting the difference makes that request understandable.

## How to decide

Approve revision A, replace it with B and replay the old decision. Verify B stays paused. Exercise each row above and the [review scenarios](../HUMAN_IN_THE_LOOP.md) separately.

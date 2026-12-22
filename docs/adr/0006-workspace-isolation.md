# Where can an agent edit files and run tests?

**ADR 0006 · Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

**Give each writer a disposable copy of the code and restrict what its processes can access.**

## Why a second folder is only half the answer

Imagine you are halfway through changing the checkout page. Your edits are on your laptop and have not been committed. Meanwhile, PAY-42 asks an agent to fix duplicate notifications in the same repository.

A separate copy keeps the agent from overwriting your unfinished work by accident. But a test script running as your usual account might still read files in your home directory. Changing its working directory does nothing to prevent that.

| Question | What handles it? |
| --- | --- |
| Which files should the agent edit? | A temporary working copy created from the exact commit recorded on the card. |
| Which other files and services can it reach? | Restrictions enforced by the operating system or an isolated runtime, applied to the agent, tests and child processes. |
| What survives when the copy is removed? | A patch, the base commit, test results and selected redacted logs saved by OpenSDLC outside the temporary directory. |

## What happens to PAY-42?

1. **Prepare.** OpenSDLC records the base commit and creates a clean, temporary copy. Your uncommitted changes stay in your checkout. Parallel writers each get their own copy.
2. **Restrict access.** Start the worker with only the allowed files and process privileges. Keep the original checkout, host home directory, database credentials and Docker socket out of reach. Deny network access unless a specific connection is approved. Keep provider credentials outside worker-readable files.
3. **Edit and test.** The worker changes the notification handler. The runner executes the replay test under the same access restrictions. Even a test supplied by the repository can read or write files.
4. **Collect the result.** A trusted component compares the working copy with the recorded commit, collects the patch and test evidence, and screens the output for sensitive material. Save it before cleanup. A developer can review the patch later without applying it to their checkout.
5. **Clean up.** Stop the worker and any child processes, then remove the temporary copy. If cancellation interrupts collection, mark incomplete results clearly. If cleanup cannot be verified, flag the workspace and prevent reuse.

## Why these choices?

Editing the original checkout is fast but risks unrelated files. A Git worktree gives a separate working directory while sharing repository metadata. It can help prepare the copy, but exposing shared Git metadata could let the worker change the original repository. Export a clean snapshot or restrict access to that metadata.

A restricted container is one candidate. A dedicated virtual machine offers a stronger boundary at a higher startup cost. The mechanism is still open. Measure setup and cleanup time. If the required restrictions cannot be applied, block execution instead of falling back to an unrestricted process.

## How to decide

Use a synthetic repository. Start with one harmless uncommitted change and put a marker file outside the workspace.

- Confirm both the worker and a test subprocess cannot read the marker or write to the original checkout.
- Complete a run. Compare the original checkout with its starting state, including the uncommitted change. Remove the temporary copy and verify the patch and test report still open.
- Cancel during a test. Verify no child process survives and no partial result is marked successful.
- Disable the isolation mechanism. Verify that no edit or test process starts.

Record the tested platform, restrictions, failures and timings before accepting this decision.

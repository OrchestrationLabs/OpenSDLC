# Human review and escalation

[Documentation guide](README.md) · [Column settings](WORKFLOW_CONFIGURATION.md) · [Agent execution](AGENT_ORCHESTRATION.md) · [Approval design](adr/0005-human-in-the-loop.md)

**Design proposal.** Let routine changes advance when the evidence supports them. Ask a person for a specific decision when the action is sensitive. Show why a card stopped and what can unblock it.

## Evaluate each action

Evaluate before dispatch and again before advancing with the result. A harmless request can produce a sensitive diff. The policy engine evaluates actual file changes, permissions and check results. Agent confidence may prompt extra scrutiny but cannot reduce the required review.

Apply the first matching rule. Project restrictions always take precedence over a column setting.

| Condition | Result | What the operator sees |
| --- | --- | --- |
| Forbidden action, including publication in v0.1 | Block | Policy reason, no approval button |
| Unknown execution outcome | Pause | Reconcile the original operation before retrying |
| Budget exhausted or required evidence missing | Pause | Remaining limits or missing artifacts and required remedy |
| Required check failed | Failure route | Failure log and bounded correction option if allowed |
| Risk unknown | Pause | Missing classification and request for assessment |
| Manual step | Wait | Required human output and completion criteria |
| Mandatory review, always-review mode or conditional threshold reached | Request review | Specific action, evidence and available decisions |
| All other permitted actions | Continue | Checks passed and recorded reason |

With no local setting, use conditional review at **high** risk. Low-risk documentation and medium-risk business logic may continue after required checks. Authentication changes, schema changes and critical actions require explicit review. Automatic mode removes optional prompts only. The first demo explicitly requires plan approval.

## What appears in the review panel

**Example request** — Allow the implementation agent to edit a disposable working copy for the duplicate-notification fix?

Show the requested scope, plan revision, base commit, relevant files, risk triggers, remaining limits and applicable checks. Link to the exact artifacts. A plan review can precede a diff. A diff review requires the proposed changes and associated test results.

| Decision | Effect |
| --- | --- |
| Approve | Authorize only the requested action on this revision and recheck current restrictions before resuming. |
| Request changes | Record the reason, consume a revision allowance and invalidate affected evidence. Pause if the allowance is exhausted. |
| Reject | End this run with the reason and retain its history. |

A timeout leaves the action unapproved. Keep the pending decision visible after restart. Cancellation closes unresolved requests and prevents new dispatches.

## Prevent stale or repeated decisions

Bind approval to the run, stage attempt, action, base commit, evidence hashes and policy revision. Check reviewer permissions at decision time. Persist the decision and resume command atomically. Only one competing submission can resolve the wait. Show the recorded result to the other reviewer.

A changed diff or tighter policy requires a fresh evaluation. A reviewer resolving a merge conflict creates new evidence. Repeat the checks before requesting approval again.

## Acceptance scenarios

1. A documentation edit passes link checks. With default settings, record the reason and advance without a prompt.
2. An agent edits an authentication file during that same task. Reclassify the result and request review even if the agent reports low risk.
3. Restart during plan review and submit approval twice. Resume one implementation attempt.
4. Replace a reviewed diff and submit the old approval. Reject it as stale and display the current revision.
5. Attempt to publish a draft pull request in v0.1. Block the operation even if a supervisor recommends it.

# Trigger a deployment for low-risk changes

## Modes

| Mode | Low risk | Medium, high or critical | Unknown or denied |
| --- | --- | --- | --- |
| Off · default | Nothing | Nothing | Nothing |
| Ask | A person presses **Deploy** | A person presses **Deploy** | Blocked |
| Automatic for low risk | Starts by itself | A person presses **Deploy** | Blocked |

- Each environment has its own mode. Production can stay on Ask while a test environment is automatic.
- [Low risk](../classify-risk/design.md#proposed-defaults) needs low damage and a small chance of a mistake, so by default only small documentation changes qualify. Marking another area low also widens automatic deployment. Show this in the settings.
- **Watch first.** Before an environment can be automatic, it records what it would have deployed. Offer the switch after 50 such changes over at least 30 days, none of them reverted or repaired. The operator sees the list. A miss starts the count again.
- **Leave time to stop it.** An automatic deployment waits 10 minutes with **Cancel** on the card. At most 5 a day start by themselves per environment. After that a person decides. Both numbers are settings.

## Before a trigger

- Deploy only a merged commit. A person or the repository's own rules merge the pull request. OpenSDLC does not.
- Every question must have been analysed. An answer of "not analysed" always asks a person.
- Classify the risk again on the merged diff. The merge may include more than the reviewed patch. Bind the decision to that commit and its passed checks.
- A change to a pipeline file, a deployment setting, a database migration or a dependency is never low risk here, whatever the project's rules say.
- One deployment runs at a time per environment. If a newer commit is already deployed, do not trigger the older one.
- Check the switch, the mode and the risk once more right before the trigger.

## Trigger

- Execution owns the trigger and its operation ID. Governance decides the risk. The pipeline sits behind a port. Start with GitHub Actions and one named workflow per environment. Pass only the commit and the operation ID. Never pass text that an agent or an issue wrote.
- The host holds a credential that may only start and read that workflow. No agent, prompt, log or workspace sees it. OpenSDLC holds no production credential. Approval rules in GitHub still apply.
- Save the operation ID before the call. If the answer is lost, look for a pipeline run with that ID. GitHub may show a run only after a while, so not finding it does not prove that nothing started.
- After 10 minutes without a run the deployment is **Unknown**. Keep looking, send no second trigger, block every other deployment to that environment, turn its automatic mode off and ask the operator to check the pipeline.
- The operator links the run that they found, or confirms that nothing started. Only then can a new deployment start, with a new operation ID. Keep both in the history. If the first run still appears later, show both and tell the operator.

## Afterwards

- Show the pipeline's state and link on the card. A pipeline that ends without a clear result counts as failed.
- After a failure, turn automatic deployment off for that environment, keep the reason and tell the operator. Only a person turns it on again. Do not roll back by itself: the pipeline owns the rollback.
- Turning the mode off stops new triggers. It does not stop a pipeline that already runs.

**Parked idea** — Watch the service after a deployment and offer the previous version when it gets worse.

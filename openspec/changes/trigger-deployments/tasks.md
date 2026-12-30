# Trigger a deployment for low-risk changes

Requires merged pull requests, [settings](../add-settings/tasks.md), [risk rules](../classify-risk/tasks.md) and [recovery](../recover-interrupted-execution/tasks.md).

- [ ] 1.1 Decide with a fake pipeline. Test every mode against every risk level, the merged diff, the files that are never low risk, the record needed before automatic mode, the waiting time and the daily limit.
- [ ] 1.2 Trigger once. Test a lost answer, a run that appears late or never, a repeated message, an older commit and a switch turned off in the last moment.
- [ ] 1.3 Add GitHub Actions behind the port, tested with recorded responses. Verify that the credential can do nothing but start and read the workflow.
- [ ] 1.4 Show the state on the card. Test a failed, a cancelled and an unanswered pipeline, and that automatic mode turns off.
- [ ] 1.5 After separate approval, deploy to a test environment. Record evidence in [ADR 0016](../../../docs/adr/0016-deployment-trigger.md) before anyone sets production to automatic.

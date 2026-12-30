# Trigger the team's own pipeline

**ADR 0016 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/trigger-deployments/tasks.md)

- **Decision** — OpenSDLC may start an existing pipeline for a merged commit, and never deploys by itself. Without a person it does so only for low risk, classified again on the merged diff, in an environment that the operator set to automatic. The default is off. A failure turns automatic mode off.
- **Why** — The team's pipeline already holds production access, its approvals and its rollback. Copying those would put production credentials next to agents. Risk comes from fixed rules, so an agent cannot talk its way to production.
- **Check** — Try every mode with every risk level. Lose the answer of a trigger, with the pipeline run visible at once, late and never, and count at most one. Let an agent and an issue ask for a deployment and verify that nothing starts. Verify that the credential can start and read one workflow only.

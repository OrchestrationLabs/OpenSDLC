# Choose the workflow runtime

**ADR 0002 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/resume-approved-run/tasks.md)

- **Decision** — Use [Wolverine](https://github.com/JasperFx/wolverine) on PostgreSQL for messaging, the transactional inbox and outbox, durable scheduling and sagas. Wolverine is not a workflow engine. OpenSDLC owns routing in one generic run saga inside Execution. The saga reads the pinned workflow version, decides what starts next and owns durable waits. Build no designer, workflow language or replay, and no saga class per workflow. OpenSDLC enforces policy, records approvals and projects run events onto a read-only board. [Marten](https://github.com/JasperFx/marten) is the candidate store for run events. [Temporal](https://github.com/temporalio/temporal) is the fallback. [Elsa](https://github.com/elsa-workflows/elsa-core) is no longer a candidate.
- **Why** — A state change and its outgoing messages commit in one transaction, and no extra service runs. Gates, escalation and loop limits are product rules, so the routing belongs to OpenSDLC. Elsa still needed a separate outbox, and the board replaces its designer. Temporal has broader adoption but needs a server. All four use MIT licenses. Accept three risks: one small vendor maintains Wolverine and Marten, adoption is far lower than Temporal's, and the child saga and compensation features are new in Wolverine 7. Pin exact versions.
- **Check** — Give the trial two developer-days for one question: can one generic saga run operator-defined columns and pass six [failure gates](../../openspec/changes/resume-approved-run/specs/approval-recovery/spec.md)? The gates are a host killed mid-step, a silent agent, a message that always fails, simultaneous completions, a stale reply and a timeout pending across a restart. If a gate fails or time runs out, count the trial as failed and repeat it with Temporal. Record results here before deciding. After acceptance, verify version pinning, restart and upgrade of both waits, competing approvals and cancellation as [build work](../../openspec/changes/resume-approved-run/tasks.md#after-acceptance) with no time box. Compare Marten with EF Core saga storage there. Reopen this decision if one of those checks cannot pass.

## Trial result

**All six gates passed** with Wolverine 7.4.3 on 2026-12-29, with fake agents and one host at a time. The [trial](../../trials/WorkflowRuntime/README.md) holds the steps, the evidence per gate and what was not tested. Temporal was not needed. The decision stays Proposed until another contributor reproduces the result.

Accepting Wolverine has two consequences:

- Its handlers, sagas and messages must be public. [ADR 0014](0014-module-structure.md) keeps them internal, so its rule needs an exception. The architecture tests must then stop other modules from using them, because the compiler no longer does.
- Npgsql and two `Microsoft.Extensions` packages move to version 11 while EF Core stays on 10.

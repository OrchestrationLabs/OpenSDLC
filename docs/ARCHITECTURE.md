# Architecture

[Start here](README.md) · [Board walkthrough](PRODUCT.md#walkthrough) · [Roadmap](ROADMAP.md)

**Proposed design.** React shows the board. A run saga in the .NET app runs the route. The same app enforces policy and records approvals.

## Components

**Phase 0** ends with the [two-column demo](ROADMAP.md#phase-0).

- Build the [.NET API](../openspec/changes/bootstrap-local-stack/tasks.md#api) and [React UI](../openspec/changes/bootstrap-local-stack/tasks.md#ui) in parallel. Show whether the API is reachable.
- Use [Aspire](../openspec/changes/bootstrap-local-stack/tasks.md#local-startup) to start both with PostgreSQL. Verify saved data survives a restart.
- Run a [fake agent](../openspec/specs/offline-agent/spec.md) in [CI](../openspec/changes/bootstrap-local-stack/tasks.md#ci). No model account is needed.

## Workflow rules

**Proposed · v0.1** — [Try Wolverine](adr/0002-workflow-orchestration.md) with one generic run saga. Wolverine is not a workflow engine, so OpenSDLC owns the routing rules. The [trial](../trials/WorkflowRuntime/README.md) passed its six gates, so Temporal is not needed unless reproduction fails. Discard the hard-coded Phase 0 script.

1. OpenSDLC validates commands, checks [policy](adr/0011-risk-classification.md) and stores approvals.
2. The run saga executes the pinned route and owns progress, waits and cancellation. Every wait schedules a timeout unless it is an open human wait.
3. Run events feed a read-only [board projection](adr/0007-board-projection.md). [SSE](../openspec/changes/review-local-change/design.md#api-and-events) delivers board summaries and the conversation of the open card.
4. Reassess the actual patch against [checks and evidence](adr/0013-checks-and-artifacts.md) before handoff.
5. A stage receives the accepted results of earlier stages, such as the approved plan, exactly as stored. Never pass it the card's conversation or a model's summary of it, because a summary can drop or change what the operator approved.

## Approval and recovery

| What went wrong? | What happens next? |
| --- | --- |
| The app restarted during review | Restore the same plan and workflow version. |
| You clicked Approve twice | Resume once. Show the recorded decision. |
| The plan changed | Ask again for the new revision. |
| OpenCode stopped responding | Check the original session. If the result is unclear, pause before another edit. |
| An agent never replied | The wait times out. Pause the run and show the reason. |
| A message kept failing | Stop retrying at the configured limit. Pause the run and keep the message for replay. |
| A reply arrived for an old attempt | Ignore it and record why. |

Every unfinished run has a message in flight, a scheduled timeout or an open human wait. A human wait is a pending approval, a required question, a Manual result or a pause awaiting Resume. A run with none of the three is stuck. v0.1 [checks this on a schedule](../openspec/changes/recover-interrupted-execution/tasks.md#stuck-runs) and pauses stuck runs.

The proposed v0.2 [Supervisor](adr/0010-supervisor-authority.md) is a deterministic watchdog. It applies the same rule and can propose a pause.

A proposed v0.5 [Chief of staff](adr/0018-chief-of-staff.md) answers questions about the board and decides nothing.

OpenSDLC stores [one conversation per card](../openspec/changes/human-agent-collaboration/design.md). Wolverine's [inbox and outbox](adr/0008-background-dispatch.md) commit each command with its state change. [Actor frameworks](adr/0009-defer-actors.md) are deferred.

[Approval tests](../openspec/changes/resume-approved-run/specs/approval-recovery/spec.md) · [Interrupted edits](../openspec/changes/recover-interrupted-execution/specs/dispatch-recovery/spec.md)

## Safety and evidence

Authenticate the [local operator](adr/0012-local-operator.md). Run OpenCode, tools and tests in a [sandbox](adr/0006-workspace-isolation.md). Try OpenShell first. Save the patch and redacted results before cleanup. Block work if the restrictions fail.

## Module layout

**Proposed** — [ADR 0014](adr/0014-module-structure.md). Follow the [code rules](../AGENTS.md#code-rules).

```text
Modules/<Module>/
  <Module>Module.cs     registers the module, for the host only
  Contracts/            entry point, commands, events and the plain data they carry
  Domain/
    Entities/  ValueObjects/  Rules/  Enums/
  Application/
    <Module>Api.cs      implements the entry point until Wolverine handlers replace it
    <UseCase>/          one folder per use case, named verb then noun
    Ports/              interfaces that Infrastructure implements
      <External>/       a port that an integration implements, such as AgentRuntime
  Infrastructure/
    Persistence/        context, mappings and stores in the module's own schema
      Migrations/
    <Concern>/          any other adapter, such as Dispatch
```

| Place | Holds | Never holds |
|---|---|---|
| Module root | Only `<Module>Module.cs` | Anything another module needs |
| `Contracts` | The entry point `I<Module>Api`, later commands, queries and events. Ids, plain data and the refusals of each action. | A rule or its value. EF Core or DI types. A reference to another layer. |
| `Domain` | Entities, value objects, rules and every value a rule uses, such as a limit | Framework types or storage |
| `Application` | Use cases and the ports they need | A reference to `Infrastructure` |
| `Infrastructure` | Implementations of the ports, EF Core mappings and migrations | Business rules |
| Host | HTTP endpoints with their request and response types, connection names, configuration and the wording of errors | Business rules |

- Only `Contracts` is public to other modules. One registration class at the module root, `<Module>Module`, is public for the host alone. Mark the rest `internal` so the compiler enforces the boundary.
- A port belongs to the module that needs it. Execution owns the agent runtime and sandbox ports. Projects owns the Git port. Artifacts owns the storage port. `Integrations` implements them, with one project per external system.
- An integration has one public class, `<Name>Integration`, that registers it for the host. The module lets that project see its internal port. The integration uses only the port and the types the port carries. Such a port has its own folder below `Ports`, and the build refuses an integration that uses any other port.
- A module that checks input or changes state has all four layers. Only a pure projection, such as Boards, may skip `Domain` and `Application`. Never skip a layer to keep a change small.
- The host has one folder per subject, such as `Runs`. Past about ten files, group its types in `Requests` and `Responses`. They are the HTTP contract, so keep them out of a module's `Contracts`.
- Create a folder inside a layer with the first file of its kind. Keep `Contracts` flat until it passes about ten files. Then group it by subject and leave the entry point at its root. A namespace follows its folder.
- A use case commits once, inside one module. Never span modules with a transaction. Send a message instead. Add no unit-of-work type: the EF Core context is one. A store saves its own change until Wolverine dispatches the handlers. Then its middleware commits each handler with its outgoing messages, and stores stop saving.
- In the UI, use `features/<name>/{api,components,hooks,pages,rules}` beside `shared/` and `app/`.

Code that several modules share has four homes. Create none of them before its third user.

| Shared code | Home |
|---|---|
| Small framework-free types that the `Domain` or `Contracts` of several modules need | `SharedKernel/`, such as `Result`. It references no module and no framework. |
| Telemetry and health for every service | `OpenSDLC.ServiceDefaults/` |
| HTTP behaviour for every endpoint, such as the error format, sign-in and request filters | `OpenSDLC.Api/` |
| Test fakes, builders and fixtures | `Support/` in each test project |

## Decisions

Read the [architecture proposals](adr/README.md) or [record a new decision](adr/README.md#when-to-add-an-adr).

<details>
<summary>Stack, system diagram and proposed folders</summary>

- **Backend** — .NET 10, ASP.NET Core, Wolverine and EF Core. Marten is a candidate for run events only. Test migrations against real PostgreSQL.
- **UI** — React, TypeScript, Vite, shadcn/ui and [Dice UI Kanban](https://diceui.com/docs/components/base/kanban). Keep drag logic in the board component. Test keyboard use and refused moves. Credit copied components.
- **Local development** — Aspire, Docker, OpenTelemetry, xUnit and Testcontainers. CI uses the fake agent.
- **Adapters** — Keep [OpenCode](https://opencode.ai/docs/build/api), OpenShell and Git types behind [ports](#module-layout). Keep [Wolverine](https://wolverinefx.net/guide/durability/sagas.html) and Marten types out of `Domain`. Keep credentials out of workflows. Test saved waits, concurrent approvals and session recovery with pinned versions.
- **Later** — Consider React Flow, Monaco, TanStack Query and UI types generated from the API’s OpenAPI document. The board and graph edit the same workflow. Defer brokers, Kubernetes, billing and multi-tenancy. Limit event sourcing to run events.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/runtime.dark.png">
  <img alt="The API streams events to React. Run events feed the board. OpenCode runs in a sandbox with gateway-only model access." src="assets/diagrams/runtime.png">
</picture>

[Mermaid source](assets/diagrams/runtime.mmd)

Create folders only as needed.

```text
src/
  backend/
    OpenSDLC.Api/
    OpenSDLC.AppHost/
    OpenSDLC.ServiceDefaults/
    Modules/{Projects,Boards,Workflows,Agents,Execution,Governance,Artifacts}/
    Integrations/{OfflineAgent,Sandbox,OpenCode,Git,GitHub}/
    SharedKernel/
  frontend/src/{app,features,shared}/
tests/{Unit,Integration,Architecture,EndToEnd}/
trials/
docs/assets/
examples/
infrastructure/
.github/workflows/
```

</details>

<details>
<summary>Module responsibilities and data model</summary>

| Module | Responsibility |
| --- | --- |
| Projects | Resolve the repository, environment and starting commit. Keep the accepted project knowledge. |
| Boards | Own cards, their links and their order in the backlog. Project the pinned stage and status of a started card. |
| Workflows | Validate drafts and publish versioned routes. |
| Agents | Resolve profiles, tools and model settings for an assignment. |
| Execution | Run the saga for each authorized run, record events and reconcile external work. |
| Governance | Check risk, permissions and approvals. |
| Artifacts | Track outputs and which earlier results they depend on. |
| Integrations | Implement the ports for OpenCode, OpenShell, Git, GitHub and storage. |

Each module writes its own database schema. Other modules use only its `Contracts`.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/domain.dark.png">
  <img alt="One column maps to one stage per version. Stage runs link attempts, messages, approvals and risk to the operator and pinned policy." src="assets/diagrams/domain.png">
</picture>

[Mermaid source](assets/diagrams/domain.mmd)

</details>

<details>
<summary>Parked ideas · Parallel work and budget reservation</summary>

- A Lead proposes allowed workers in one stage. The run saga schedules only authorized assignments. Workers cannot delegate. Save the reviewed result IDs, decision, reason and requested revisions.
- Before starting, record the run, stage, iteration, assignment, attempt, worker, objective, scope, profile version, base revision, input hashes, expected outputs, budget and deadline.
- Tie each result to its assignment and attempt. Save final status, immutable output references, checks, usage and any failure reason. Wait only for assigned workers. Keep late results in history. Record questions and pause for required answers.
- Use separate copies of the same commit. Apply valid patches in stable order to a fresh copy. Keep both sides of conflicts. Resolving conflicts invalidates affected checks and approvals. Test the combined tree.
- Count every attempt and round against one deadline. Reserve spending upfront, including Lead costs. Enforce the tightest project, stage and profile limits. A $10 budget allows only one $6 request at a time.
- Test skipped workers, duplicate results, conflicts and cancellation during waits. Verify assignments, remaining limits and edit count.

</details>

## Evaluation

<details>
<summary>How do we compare runs?</summary>

- Compare manual work, one agent and a team with a Lead on fresh workspaces. Keep the fixture, policy, environment and budget fixed.
- Change one factor per trial. Review quality first. Report trial counts, failures, median and range.
- Separate incompatible usage units. Unknown spend stays unknown.

### Run records

- Save fixture, commit, workflow and profile versions, runtime, model, permissions and limits.
- Record start, end, terminal state, evidence, retries, interventions, writes, tests and usage. Retain redacted failures and cancellations.

| Metric | Definition |
| --- | --- |
| Accepted fixes | Reviewed diffs passing every required check divided by all started runs |
| First-pass success | Runs passing all checks before a revision divided by all started runs |
| Time to review | Start to first reviewable diff. Report human waiting time separately and count runs without a diff. |
| Interventions | Count mandatory approvals separately from corrections and recovery actions |
| Duplicate effects | Count unintended repeated writes or publications by operation ID. Any duplicate fails the recovery gate. |
| Cost per accepted fix | Sum reported spend across all attempts, including failures, divided by accepted fixes. Report unavailable if any cost is unknown or no fix was accepted. |

</details>

## Developer examples

- [REST API and events](../openspec/changes/review-local-change/design.md#api-and-events) · [Workflow versions and approval](../openspec/changes/resume-approved-run/design.md#workflow-versions-and-approval) · [Access and cleanup](../openspec/changes/isolate-agent-workspaces/design.md#access-and-cleanup)
- [Sample agent settings](../examples/agent-settings.yaml) illustrate internal data. Configure agents in the [UI](PRODUCT.md#create-an-agent).

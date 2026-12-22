# Architecture

[Start here](README.md) · [Integrations](INTEGRATIONS.md) · [Recovery scenarios](../openspec/changes/recover-interrupted-execution/specs/dispatch-recovery/spec.md)

- **React** shows the board. The server validates every move.
- **ASP.NET Core** owns permissions, workflow versions and execution records.
- **Elsa** would save progress. **OpenCode** would run the coding sessions.
- **PostgreSQL** stores application state. Workers never receive database credentials.

## Decisions

Check the [ADR index](adr/README.md) before changing the design. [Add an ADR](adr/README.md#when-to-add-an-adr) for a new architectural choice.

- [0001 · Why start with one .NET application?](adr/0001-modular-monolith.md)
- [0002 · How does a workflow wait through a restart?](adr/0002-workflow-orchestration.md)
- [0003 · What if OpenCode starts work and the connection drops?](adr/0003-opencode-integration.md)
- [0004 · Can a team switch agent runtimes without rebuilding its board?](adr/0004-provider-agnostic-agent-runtime.md)
- [0005 · What exactly does a person approve?](adr/0005-human-in-the-loop.md)
- [0006 · Where can an agent edit files and run tests?](adr/0006-workspace-isolation.md)

## Components

- Use .NET 10, EF Core and PostgreSQL for the backend. Build the board with React and TypeScript.
- Keep provider-specific types and credentials out of workflow definitions. Isolate Elsa and OpenCode behind adapters.

<details>
<summary>Runtime diagram, technology choices and repository layout</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/runtime.dark.png">
  <img alt="The React board communicates with the modular monolith, which coordinates Elsa, persistence and isolated OpenCode sessions." src="assets/diagrams/runtime.png">
</picture>

[Mermaid source](assets/diagrams/runtime.mmd)

| Concern | Initial choice | Boundary and validation |
|---|---|---|
| Application | .NET 10, ASP.NET Core, EF Core, PostgreSQL | One database, module-owned schemas. Validate migrations against real PostgreSQL. |
| Workflow runtime | [Elsa Workflows](https://docs.elsaworkflows.io/guides/persistence) | Persist bookmarks, resume after restart, test concurrent decisions. Keep runtime objects inside the adapter. |
| Coding agent | [OpenCode server API](https://opencode.ai/docs/build/api) | Prove correlated session creation, events, cancellation, reconciliation and diff retrieval against a pinned release. |
| Board | React, TypeScript, Vite, shadcn/ui, [Dice UI Kanban](https://diceui.com/docs/components/base/kanban) | Keep drag logic behind a board component. Test keyboard operation and rejected moves. Track copied component provenance. |
| Later interfaces | React Flow, Monaco, TanStack Query, SignalR | Both board and graph edit the same definition. Query the server after missed updates. |
| Local tooling | Aspire, OpenTelemetry, Docker, xUnit, Testcontainers | Use a fake agent for CI. Keep integration tests reproducible without paid accounts. |

```text
src/
  backend/
    OpenSDLC.Api/
    OpenSDLC.AppHost/
    OpenSDLC.ServiceDefaults/
    Modules/{Projects,Boards,Workflows,Agents,Execution,Governance,Artifacts}/
    Integrations/{Elsa,OpenCode,Git,GitHub}/
    SharedKernel/
  frontend/src/{components,features,api,hooks,routes}/
tests/{Unit,Integration,Architecture,EndToEnd}/
docs/assets/
examples/
infrastructure/
.github/workflows/
```

- Create folders as needed. Defer brokers, Kubernetes, billing, multi-tenancy and full event sourcing.

</details>

<details>
<summary>Module ownership and data model</summary>

| Module | Owns | Public responsibility |
|---|---|---|
| Projects | Repository bindings and environment configuration | Resolve allowed repository and base SHA |
| Boards | Cards, ordering and column mapping | Project run state into the board |
| Workflows | Drafts, published versions and edges | Validate and compile a pinned definition |
| Agents | Profiles, tool scopes and model settings | Resolve an immutable assignment |
| Execution | Run identifiers, attempts, commands and events | Dispatch, reconcile, cancel and project status |
| Governance | Policy revisions, risk results and approvals | Authorize a specific action or suspend |
| Artifacts | Output descriptors, hashes and lineage | Resolve immutable inputs and invalidate descendants |
| Integrations | OpenCode, Git, GitHub and storage clients | Translate provider protocols and expose capabilities |

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/domain.dark.png">
  <img alt="Relationships between projects, boards, workflow versions, stages, assignments and run evidence." src="assets/diagrams/domain.png">
</picture>

[Mermaid source](assets/diagrams/domain.mmd)

- Each module writes its own schema. Query other modules through in-process interfaces.
- Store pending commands in an outbox before crossing processes. Elsa tracks waits and timers. Execution tracks external operations.

</details>

## Workflow rules

- Compile the first linear workflow into typed Elsa activities. OpenSDLC decides permissions and routes.
- Preserve stable IDs. New runs take the latest publication. Editing a draft has no runtime effect.
- Resolve profiles, inputs, output types, checks and destinations before publishing. Reject missing or ambiguous choices.
- Save column IDs, routes, stage mappings, profile and template versions, review rules and limits. Preserve old columns for active runs.
- Start with a linear sequence. Later validate group entries, exits, reachable steps, matching splits and joins, conditions and bounded loops.
- Resume the original version under current stricter rules. A missing input blocks execution. A revised plan invalidates affected results.
- OpenSDLC schedules work. A supervisor proposes tasks only for allowed workers. Workers cannot delegate further.

## Approval and recovery

- Evaluate before dispatch and again on the actual changes. Check permissions, changed files and test results.
- Save the wait before showing **Approve**. Verify reviewer, action, run, attempt, base commit, evidence hashes and policy revision.
- Store the decision and resume command atomically. One reviewer wins. Other submissions see the recorded outcome.
- Check whether Elsa already resumed. Use one operation key per run, stage, assignment and attempt. Reuse it for delivery retries.
- Start a fresh attempt for a deliberate revision. Never assume external actions happen exactly once.

<details>
<summary>API, events and failure cases</summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/approval.dark.png">
  <img alt="Review sequence showing a durable wait, one approval and a local diff." src="assets/diagrams/approval.png">
</picture>

[Mermaid source](assets/diagrams/approval.mmd)

- Require authorization, a command ID and expected revision for writes. Repeat the same command to get the same response. Reject conflicting reuse.
- Persist event ID, run, sequence, timestamp, actor, correlation ID and typed payload before notifying.
- Ignore duplicates and fetch gaps. Replay events to refresh the UI without repeating work.

| Request | Behaviour |
|---|---|
| POST /work-items/{id}/runs | Freeze base SHA and workflow version. Return run ID and initial status. |
| GET /runs/{id} | Return stage, projection revision, artifact references, permitted actions and last event sequence. |
| POST /approvals/{id}/decisions | Accept a decision, reason and evidence hash. Reject stale or previously resolved requests. |
| POST /runs/{id}/cancel | Stop scheduling and request cancellation of in-flight operations. |
| GET /runs/{id}/events?after=42 | Replay events in run sequence order after reconnect. |

| Failure | Required behaviour |
|---|---|
| Duplicate drag, event or callback | Deduplicate by command ID, provider event ID or attempt key. Enforce one active run per card initially. |
| Crash after agent accepted work | Persist intent before sending. Save the provider session ID as early as possible. Reattach or inspect existing work. If acceptance is ambiguous, pause for reconciliation. |
| Worker disappears | Expire its lease, fence stale writers and reconcile before dispatch. Never blindly replay a write. |
| Model quota exhausted | Pause and surface the limit. Resume explicitly. Never silently switch to paid API usage. |
| Agent changes a protected path | Stop before integration. Keep the diff for review and re-evaluate risk. |
| Parallel branches conflict | Use separate workspaces at the same base. Join only valid outputs. Surface conflicts, then rerun checks on the integrated diff. |
| Cancel while running | Fence further writes, request stop, quarantine uncertain workspaces and ignore late completions for routing. |

</details>

<details>
<summary>Assignment records and parallel work</summary>

| Record | Minimum content |
| --- | --- |
| Assignment | Run, stage, iteration, assignment ID, attempt, profile version, base revision, input hashes, deadline and reserved budget |
| Worker result | Assignment ID, attempt, terminal state, immutable output references, checks, usage and failure reason if applicable |
| Supervisor decision | Evaluated result IDs, proposed outcome, reason and requested revisions |

- Save accepted assignments before dispatch. Include worker, objective, scope, input references and expected outputs.
- Wait only for assigned workers. Late results remain in history and cannot complete a new attempt.
- Record questions as events. Pause when a required answer is unavailable.
- Use separate copies of the same commit. Apply patches in stable order in a fresh copy. On conflict, keep both for inspection.
- Future parallel checks should cover skipped workers, duplicate completions, conflicting patches and cancellation during waits. Verify assignments, remaining limits and edit count.
- Test the combined tree. Conflict resolution invalidates affected checks and approvals.
- Count the first round and first attempt. Retries never reset limits. One deadline covers all rounds.
- Reserve shared spending before dispatch, including supervisor usage. Apply the tightest project, stage and profile limits. With $10 left, admit at most one $6 request at a time.

</details>

## Safety and evidence

- Bind local services to loopback. Authenticate users and guard writes against cross-origin requests.
- Treat issues, repository files, model output and tool results as untrusted. They grant no authority.
- Restrict mounts, processes, network and credentials. Exclude the host home directory, Docker socket and production or publishing secrets.
- Collect the actual diff and redacted test evidence before cleanup. Stop child processes. Quarantine uncertain workspaces.
- Store metadata in PostgreSQL and content by immutable hash under a controlled root. Check type, size, path and schema.
- Keep the original plan, base commit and test evidence available for pending decisions.
- Track producer, parent hashes, base commit, run, stage and attempt. Redact before storage or streaming.
- Measure latency, failures, interventions and usage. Expire logs and workspaces while preserving pending review evidence.

## Evaluation

<details>
<summary>How to compare runs</summary>

- Compare manual work, one agent and a supervised team on fresh workspaces. Keep the fixture, policy, environment and budget fixed.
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

Configure [agents and columns](PRODUCT.md#create-an-agent) in the UI. These independent sketches illustrate internal settings. No YAML file or importer is required.

<details>
<summary>Example 1 · Offline agent profile with synthetic paths and tools</summary>

```yaml
id: notification-fixer
revision: 1
runtime: fake
connectionRef: local-fixture
model: deterministic-patch
instructions: |
  Apply the approved plan in the assigned workspace.
  Return a patch and explain which replay test verifies the change.
inputs: [approved-plan]
outputs: [candidate-diff, change-summary]
tools:
  required: [workspace.read, workspace.patch]
  optional: [fixture.replay]
permissions:
  writePaths: ["src/notifications/**", "tests/notifications/**"]
  network: deny
context:
  scope: attempt
  required: [approved-plan, acceptance-criteria]
  maxInputTokens: 8000
limits:
  timeoutMinutes: 10
  maxAttempts: 2
```

</details>

<details>
<summary>Example 2 · A supervisor selects workers, then a replay check runs</summary>

```yaml
column:
  id: build
  name: Implementation
  entry: implement
  stages: [implement, verify]
stages:
  - stage: implement
    inputs: [approved-plan]
    mode: supervisor
    supervisor: tech-lead
    agents: [backend, frontend]
    join: all-assigned
    workspace: isolated-per-agent
    limits:
      maxConcurrent: 2
      maxIterations: 3
      maxAttempts: 2
      timeoutMinutes: 30
      maxCostUsd: 10
    approval:
      mode: conditional
      reviewAt: high
    outputs: [integrated-diff]
    routes: {success: verify, failure: inspect, blocked: review}
  - stage: verify
    mode: check
    check: replay-notification
    inputs: [integrated-diff]
    outputs: [test-report]
    routes: {success: testing, failure: inspect, blocked: review}
```

</details>

<details>
<summary>Example 3 · Two agents run in parallel and both must finish</summary>

```yaml
stage: implementation
inputs: [approved-plan]
agents: [backend, frontend]
mode: parallel
join: all
workspace: isolated-per-agent
limits:
  maxConcurrent: 2
  timeoutMinutes: 30
  maxAttempts: 2
approval:
  mode: conditional
  reviewAt: high
outputs: [integrated-diff]
routes:
  success: testing
  failure: inspect
  blocked: review
```

</details>

# OpenSDLC architecture

[Product behaviour](PRODUCT.md) · [Validation plan](ROADMAP.md) · [Contributor rules](../AGENTS.md) · [Decision records](adr/README.md)

**Proposed design.** Validate the two engine integrations before committing to their persistence models. The diagrams describe target responsibilities. Only the local, single-operator path is in v0.1.

## Runtime boundaries

```mermaid
flowchart TB
    UI[React board and review panels] -->|REST commands and queries| API[ASP.NET Core API]
    API -->|SignalR notifications| UI
    subgraph App[Modular monolith]
      API --> B[Projects and Boards]
      API --> E[Execution]
      B --> W[Workflow definitions]
      W --> X[Elsa adapter]
      E --> X
      X --> G[Governance]
      X --> A[Agent activity]
      A --> R[Agent profiles and artifacts]
      A --> O[OpenCode adapter]
    end
    E --> P[(PostgreSQL)]
    X --> P
    R --> F[Local artifact store]
    O --> S[OpenCode in isolated workspace]
    S --> M[Selected model provider]
    E -. approved publication .-> H[GitHub adapter]
```

Use one ASP.NET Core deployment with a hosted dispatcher and separate, disposable execution environments. The API owns operator identity and authorization. The agent has no database credentials. A Git worktree separates files and branches. Enforce isolation separately with restricted processes or containers, mounts, network and credentials.

### Candidate stack and exit criteria

| Concern | Initial choice | Boundary and validation |
|---|---|---|
| Application | .NET 10, ASP.NET Core, EF Core, PostgreSQL | One database, module-owned schemas. Validate migrations against real PostgreSQL. |
| Workflow runtime | [Elsa Workflows](https://docs.elsaworkflows.io/guides/persistence) | Persist bookmarks, resume after restart, test concurrent decisions. Keep runtime objects inside the adapter. |
| Coding agent | [OpenCode server API](https://opencode.ai/docs/build/api) | Prove correlated session creation, events, cancellation, reconciliation and diff retrieval against a pinned release. |
| Board | React, TypeScript, Vite, shadcn/ui, [Dice UI Kanban](https://diceui.com/docs/components/base/kanban) | Keep drag logic behind a board component. Test keyboard operation and rejected moves. Track copied component provenance. |
| Later interfaces | React Flow, Monaco, TanStack Query, SignalR | Both board and graph edit the same definition. Query the server after missed updates. |
| Local tooling | Aspire, OpenTelemetry, Docker, xUnit, Testcontainers | Use a fake agent for CI. Keep integration tests reproducible without paid accounts. |

## Ownership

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

Each module writes only its own records. Use in-process interfaces for queries and a persistent outbox for commands crossing a process boundary. Elsa owns the workflow cursor, bookmarks and timers. Execution owns the external operation ledger. The UI reads projections. Never let a column update advance Elsa independently.

## Domain model

```mermaid
erDiagram
    PROJECT ||--o{ REPOSITORY : binds
    PROJECT ||--o{ BOARD : owns
    BOARD ||--o{ BOARD_COLUMN : contains
    BOARD ||--o{ WORK_ITEM : tracks
    BOARD }o--|| WORKFLOW_DEFINITION : selects
    WORKFLOW_DEFINITION ||--o{ WORKFLOW_VERSION : publishes
    WORKFLOW_VERSION ||--|{ STAGE : includes
    STAGE ||--o{ TRANSITION : routes
    STAGE ||--o{ ASSIGNMENT : schedules
    AGENT_VERSION ||--o{ ASSIGNMENT : configures
    WORK_ITEM ||--o{ WORKFLOW_RUN : starts
    WORKFLOW_VERSION ||--o{ WORKFLOW_RUN : pins
    WORKFLOW_RUN ||--o{ STAGE_RUN : records
    STAGE ||--o{ STAGE_RUN : instantiates
    STAGE_RUN ||--o{ AGENT_RUN : dispatches
    STAGE_RUN ||--o{ APPROVAL_REQUEST : requires
    STAGE_RUN ||--o{ ARTIFACT : produces
    WORKFLOW_RUN ||--o{ EXECUTION_EVENT : emits
```

A published version captures stage IDs, edges, stage-to-column map, agent versions, approval settings and bounded retries. Keep referenced columns available to active runs even after a board redesign. New runs take the latest published version. Resuming a run keeps its snapshot and reapplies current restrictive policies. Editing a draft has no runtime effect.

For v0.1, compile a linear list into a sequence of typed activities. A later graph compiler validates all destinations, fork/join pairs, reachability, explicit conditions and a bound for every loop. An optional supervisor may propose a plan or delegation within an approved list. Policy and routing remain deterministic.

## Command and event contracts

Illustrative API for the first slice. Mutations require authorization, a command ID and the expected resource revision. Replaying a command returns the prior result. Conflicting reuse returns a conflict.

| Request | Behaviour |
|---|---|
| POST /work-items/{id}/runs | Freeze base SHA and workflow version. Return run ID and initial status. |
| GET /runs/{id} | Return stage, projection revision, artifact references, permitted actions and last event sequence. |
| POST /approvals/{id}/decisions | Accept a decision, reason and evidence hash. Reject stale or previously resolved requests. |
| POST /runs/{id}/cancel | Stop scheduling and request cancellation of in-flight operations. |
| GET /runs/{id}/events?after=42 | Replay events in run sequence order after reconnect. |

Events include event ID, run ID, sequence, timestamp, actor, correlation ID and typed payload. Persist before notifying. Clients discard duplicates and query gaps. Store redacted logs separately. Event replay repairs the UI, never replays agent commands.

## Approval and recovery

```mermaid
sequenceDiagram
    actor User
    participant App as OpenSDLC
    participant Engine as Elsa
    participant Agent as OpenCode
    User->>App: Start card with command ID
    App->>Engine: Dispatch pinned workflow
    Engine->>Agent: Run research through adapter
    Agent-->>Engine: Plan and session ID
    Engine->>App: Record plan and review request
    Engine->>Engine: Persist waiting bookmark
    App-->>User: Show evidence when ready
    User->>App: Approve exact plan revision
    App->>App: Validate actor and store decision
    App->>Engine: Resume once via outbox
    Engine->>Agent: Implement approved plan
    Agent-->>Engine: Diff and execution result
    Engine->>App: Record test result and diff
    App-->>User: Display local review
```

Bind a decision to run, stage attempt, action, base SHA, artifact hashes and policy revision. Advertise the request as actionable only once the wait is durable. Commit the decision and resume command together using a conditional write. On delivery, reconcile an already-consumed bookmark with workflow state. A new diff invalidates prior consent to publish.

| Failure | Required behaviour |
|---|---|
| Duplicate drag, event or callback | Deduplicate by command ID, provider event ID or attempt key. Enforce one active run per card initially. |
| Crash after agent accepted work | Persist intent before sending. Save the provider session ID as early as possible. Reattach or inspect existing work. If acceptance is ambiguous, pause for reconciliation. |
| Worker disappears | Expire its lease, fence stale writers and reconcile before dispatch. Never blindly replay a write. |
| Model quota exhausted | Pause and surface the limit. Resume explicitly. Never silently switch to paid API usage. |
| Agent changes a protected path | Stop before integration. Keep the diff for review and re-evaluate risk. |
| Parallel branches conflict | Use separate workspaces at the same base. Join only valid outputs. Surface conflicts, then rerun checks on the integrated diff. |
| Cancel while running | Fence further writes, request stop, quarantine uncertain workspaces and ignore late completions for routing. |

Use a stable operation key per run, stage, assignment and attempt. Transport retries reuse that key. Deliberate revisions create a fresh attempt. No cross-system exactly-once guarantee is assumed.

## Trust and evidence

- Bind local services to loopback by default. Authenticate the operator and protect state-changing endpoints from cross-origin requests. Keep provider credentials in their own credential stores.
- Treat repository text, issues, generated output and tool responses as untrusted input. Never allow them to grant permissions. Derive a tool allowlist from the intersection of project, stage and agent limits.
- Give workers only their workspace and explicit resource budgets. No host Docker socket, host home directory or production credentials. Run fixed tests in isolation too. Keep publishing credentials outside the worker.
- Store artifact metadata in PostgreSQL and content by immutable hash under a controlled root. Check type, size, path and schema before consumption. Record producer, parent hashes and base commit. Redact secrets before persistence and streaming.
- Correlate traces by run, stage and attempt. Track latency, failure classes, interventions and provider-reported usage. Expire live logs and workspaces under explicit retention settings. Preserve evidence required for pending reviews.

## Proposed repository layout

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
docs/{adr,assets}/
examples/
infrastructure/
.github/workflows/
```

Create folders only when they have content. Start with logical modules. Extract a service only when evidence shows an independent scaling or isolation requirement. Defer brokers, Kubernetes, billing, multi-tenancy and full event sourcing.

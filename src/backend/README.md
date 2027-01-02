# Backend

[Architecture](../../docs/ARCHITECTURE.md#module-layout) · [Code rules](../../AGENTS.md#code-rules) · [Commands](../../AGENTS.md#verification) · [Tasks](../../openspec/changes/bootstrap-local-stack/tasks.md#api)

One ASP.NET Core host, its modules and its integrations. Build it with the .NET 10 SDK, the current LTS.

## Run everything

One command starts PostgreSQL, the API and the UI. Run it from the repository root.

```sh
dotnet run --project src/backend/OpenSDLC.AppHost
```

| Open | Address |
| --- | --- |
| UI | <http://localhost:5173> |
| API | <http://localhost:5000/health> |
| Aspire dashboard | The login link that the command prints |

- It needs Docker running and Node.js 26. The UI does not install on an older Node.
- The API waits for the database and applies its migrations at startup. The UI waits for the API.
- The UI asks for the [sign-in secret](../frontend/README.md#sign-in) of this installation.
- Aspire generates the database password on the first run and keeps it under `.aspire/secrets/` in your user folder. Nothing secret is in the repository.
- Data lives in a Docker volume and survives a restart. Remove the volume whose name ends in `postgres-data` to start empty.
- Stop with Ctrl+C. That also removes the database container.
- [`LocalStack.cs`](OpenSDLC.AppHost/LocalStack.cs) holds the names, paths and the UI port.

## Build artifact

After the checks pass on `main`, [CI](../../CONTRIBUTING.md#ci) publishes the API and keeps it for seven days as the workflow artifact `opensdlc-api-<version>`. The version is `0.0.0-g` and the first 12 characters of the commit. The [UI artifact](../frontend/README.md#build-artifact) of the same run carries the same version.

- `OpenSDLC.Api.dll` holds the version followed by `+` and the full commit as its informational version.
- To make the same build, run this from the repository root. A build without `Version` reports `1.0.0`.

```sh
dotnet publish src/backend/OpenSDLC.Api --configuration Release --output artifacts/api -p:Version=0.0.0-g$(git rev-parse --short=12 HEAD)
```

- Start it with `dotnet OpenSDLC.Api.dll` from its folder. It needs the ASP.NET Core 10 runtime and the connection string `ConnectionStrings__opensdlc`.

## Layout

Folders marked planned do not exist yet. Create each one with the task that needs it. The [architecture guide](../../docs/ARCHITECTURE.md#module-layout) is the authority.

```text
src/backend/
  OpenSDLC.slnx               solution
  CodeRules.globalconfig      analyzer rules for every project
  OpenSDLC.Api/               host: composes the modules and maps HTTP endpoints
  Modules/
    Projects/                 one project per module
      ProjectsModule.cs       public: registers the module, for the host only
      Contracts/              public: the only types another module may use
      Domain/                 internal: no framework types
        Entities/ ValueObjects/ Rules/
      Application/            internal: use cases
        Ports/                interfaces that Infrastructure implements, or an integration from a folder below
      Infrastructure/         internal
        Persistence/          context, mappings, stores and Migrations/ in the module's own schema
    Execution/                runs, their conversation and the agent port. In memory for now.
    Boards/ Workflows/ Agents/ Governance/ Artifacts/    planned
  Integrations/               implements the ports that modules own, one project each
    OfflineAgent/             scripted agent for the Phase 0 demo
    OpenCode/ Sandbox/ Git/ GitHub/    planned
  OpenSDLC.AppHost/           local startup with Aspire: PostgreSQL, the API and the UI
  OpenSDLC.ServiceDefaults/   telemetry that every service sends the same way
  SharedKernel/               small types that several modules share, such as Result
tests/
  Architecture/               module and code rules, with deliberate violations
    Support/{Rules,Subjects,Fixtures}/
  Integration/                runs the host in memory against PostgreSQL in a container
    Support/{Clients,Fixtures,Snapshots,Streams,Telemetry}/
  Unit/                       domain rules, use cases and integrations
    Support/{Builders,Fakes}/
  EndToEnd/                   planned
trials/
  WorkflowRuntime/            throwaway proof for ADR 0002. Nothing under src/ may use it.
```

References point one way:

- The host references every module. Nothing references the host except tests.
- A module uses another module only through its `Contracts`. Only the host uses a module's registration class.
- `Contracts` uses nothing else inside its module.
- Any module may use `SharedKernel`. It uses no module, integration or framework.
- Inside a module, `Domain` uses only `Domain` and `Contracts`. `Application` coordinates and never uses `Infrastructure`. `Infrastructure` stores, and implements the ports `Application` declares.
- A module owns the port for an external system it needs. `Integrations` implements the port, and no module references `Integrations`. The module names each integration that may see its internal port in an `InternalsVisibleTo`.

Details:

- `OpenSDLC.Api/` is the host. It answers `GET /health` with `{"status":"healthy"}` and references every module. `POST /projects` stores a project and `GET /projects/{id}` reads it. Every endpoint except `GET /health` and `POST /session` needs a session. The host answers only for the names `localhost`, `127.0.0.1` and `[::1]`, set as `AllowedHosts` in `appsettings.json`, so a page on another site cannot reach it by pointing its own name at this machine. An unexpected error gets an empty answer, in development too, because the developer error page would repeat the session cookie. The log has the details. [Runs](#runs) lists the other endpoints. `dotnet run` listens on `http://localhost:5000`, set in `Properties/launchSettings.json`. Pass `--urls` to change it.
- `Modules/<Module>/` holds one project per module. Only `Contracts` and the registration class at the module root, `<Module>Module.cs`, are public. Projects is the first module. It stores a named project in the `projects` schema, and the host reaches it through `IProjectsApi`, the module's entry point. Its implementation in `Application` applies the name rule and saves through `IProjectStore`. A refused name comes back as a `Result` that says why. It is not a repository: it takes and returns plain data, never the `Project` entity.
- `../../tests/Integration/` starts one PostgreSQL container for the whole run and the real host in memory, so Docker must be running. It holds its own copy of each HTTP contract, so a changed constant fails a test. [`http-contracts.txt`](../../tests/Integration/Api/http-contracts.txt) is a snapshot of every route, body, status and field, with the fields that are required, can be null or can be left out. It shows enum values and the payload of an event stream. It does not show subtypes, length limits or the heartbeat of an event stream. A changed contract fails `HttpContractSnapshotTests` and names the generated file. Check the UI types for each changed line, then copy that file over the snapshot. `../../tests/Unit/` covers domain rules, use cases and the offline agent, and needs nothing running. One test calls `git`. `../../tests/Architecture/` checks the module rules and holds the deliberate violations under `Support/Fixtures/`. `StrayModule` there is a project of its own, because its rule is about assemblies.
- `OpenSDLC.ServiceDefaults/` sends logs, metrics and traces for incoming HTTP and SQL, and metrics for the runtime: CPU time, memory, garbage collection and the thread pool. SQL needs no package: Npgsql publishes a meter and a trace source, and the defaults subscribe by name. Log lines carry their scopes, so a line logged while an agent works holds its `RunId`. Add a signal with the thing it measures: messages with Wolverine, outgoing HTTP with the first adapter that calls out.
- `../../global.json` pins the SDK to the .NET 10 line. Any 10.0 SDK works and a newer major version is refused. It also selects the Microsoft Testing Platform runner, which xunit v3 needs on SDK 10.

Set `DOTNET_CLI_TELEMETRY_OPTOUT=1` to stop the .NET CLI and the test runner from sending usage data to Microsoft.

## Runs

A run is one conversation with the [offline agent](#offline-agent). It lives in memory, so it is gone after a restart.

| Request | Result |
| --- | --- |
| `POST /runs` | Starts Planning for an objective. The client chooses the id, and repeating the request returns the same run. |
| `GET /runs/{id}` | The objective and the current stage. |
| `GET /runs/{id}/events` | The conversation as server-sent events. Each event id is the entry's sequence. |
| `POST /runs/{id}/stages/{stageRunId}/messages` | Adds an answer when it names the open question, otherwise a note. The client chooses the id. |
| `POST /runs/{id}/stages/{stageRunId}/approval` | Approves one plan revision, moves the run to Implementation and starts the patch. |
| `DELETE /runs/{id}` | Removes a finished run and closes its streams. A run that has not finished is refused with 409. |

- The stream first repeats what is stored, then stays open. To continue after entry 7, send `Last-Event-ID: 7`, as a browser does by itself, or `?after=7`.
- After 15 quiet seconds the stream sends an event of type `heartbeat`, without data and without an id. It is no entry and does not extend the session, so the stream still closes with its session, its run or the API.
- One answer wins. A second one is refused with 409. Repeating a message never sends the agent an answer it already took. If the answer did not reach the agent, the request fails and repeating the message sends it again.
- Every request needs a session from `POST /session`, which takes the [sign-in secret](../frontend/README.md#sign-in). A write also needs the `Origin` of the API itself and the session's CSRF token in `X-CSRF-Token`. By default the API listens on this machine only.
- No message approves anything. Only the approval request does. It names the revision the person read, and the agent gets that plan as it is stored.
- Approving the same revision again returns the run and starts nothing new. Another revision, an unfinished plan or a stage without one is refused with 409.
- A stage takes no new message after its plan is approved. Its conversation stays readable.
- When the agent stops with an error, or ends without the plan or patch of its stage, the conversation says so. An event that arrives after the end is refused, and so is a plan whose revision is not higher than the last. That run cannot continue.
- A question holds at most 4,000 characters, a plan 20,000 and a patch 100,000. An agent may send 50 of them in one stage. Output over a limit is refused as a whole, never cut. The conversation says which limit it broke, the agent is told to stop and the run ends, so no revision of that plan can be approved. [`AgentOutputLimits.cs`](Modules/Execution/Domain/Rules/AgentOutputLimits.cs) holds the limits.
- The API stores and sends an agent's text exactly as it came. [The UI](../frontend/README.md#pages) shows hidden characters as codes.
- The log says when the agent of a run starts, finishes or fails. A failure names only the type of the error, because its text can hold what a provider sent.
- An objective or a message holds at most 4,000 characters, a stage takes 200 messages and the API keeps 100 runs. It holds 10 open event streams per run and 50 in total. At a limit it refuses new work and drops nothing. Removing a finished run makes room. An open question can always be answered.

## Offline agent

`Integrations/OfflineAgent/` plays a scripted agent in memory. It needs no account, network or Docker, and it writes nothing to the checkout. Run its scenarios from the repository root:

```sh
dotnet test --project tests/Unit --filter-namespace "OpenSDLC.UnitTests.Integrations.OfflineAgent*"
```

- `IAgentRuntime` in `Modules/Execution/Application/Ports/AgentRuntime/` is the port. A live runtime implements the same assignments, events, answers and cancellation.
- A plan assignment proposes a plan, asks one question and revises the plan after the answer. Only a patch assignment returns a patch, and it needs an approved plan.
- Every event says that it is simulated.
- The script is for the Phase 0 demo. Its attempts are gone after a restart. To remove it, delete the project, its tests, the references to it and `AddOfflineAgent()` in the host.

## Migrations

Each module keeps its migrations and its migration history table in its own schema. [`dotnet-tools.json`](../../dotnet-tools.json) pins the `dotnet-ef` tool.

```sh
dotnet tool restore
dotnet ef migrations add <Name> --project src/backend/Modules/Projects --startup-project src/backend/Modules/Projects --output-dir Infrastructure/Persistence/Migrations
```

- The command needs no database. Review the generated file before you commit it.
- Change the generated `public partial class` to `internal`. The public surface test fails until you do.
- The code rules skip the `Migrations` folder, because the tool writes those files.
- The API applies migrations at startup. That suits one instance. Move them to a separate step before a second instance runs.

## What the architecture tests check

They live in `../../tests/Architecture/` and run with `dotnet test`. A broken rule fails the run and lists every offending type.

- **Module boundary** — a module uses another module only through its `Contracts`.
- **Public surface** — only the types under `Contracts` and the registration class at the module root are public. Another module may not use that class.
- **Contracts stand alone** — inside its module, `Contracts` uses only `Contracts`. The rule does not see a constant, because the compiler copies its value.
- **Namespace** — every type of a module, integration or shared assembly sits under the namespace named after the assembly. The other rules find them by namespace.
- **Framework-free domain** — `Domain` uses only `System`, `SharedKernel` and module types. That keeps ASP.NET Core, Wolverine, Marten, EF Core and logging out.
- **Domain direction** — inside its module, `Domain` uses only `Domain` and `Contracts`, never `Application` or `Infrastructure`.
- **Shared kernel** — `SharedKernel` uses only `System` and itself.
- **Application direction** — inside its module, `Application` never uses `Infrastructure`.
- **Integrations plug in** — no module uses a type under `Integrations`. A module declares the port and the host registers the implementation. An integration uses only the `Contracts` and `Domain/ValueObjects` of a module and the ports in a folder below `Application/Ports`, such as `AgentRuntime/`. A port directly in `Ports` is for the module's own `Infrastructure`.
- **Nothing hidden** — the host references every project under `Modules/` and `Integrations/`, so the rules see them.
- **Schema access** — every table a module maps is in the schema named after the module. The rule reads every table of each module's EF Core relational model, so split and join tables count. It does not see raw SQL.
- **No nested types** — no C# file under `src/backend` or `tests` declares a type inside another type.
- **Injected clock** — production code takes time from a `TimeProvider`. The [table below](#code-rules-in-the-build) lists what the rule sees.
- **Each rule proves itself** — a deliberate violation breaks each rule, and a test asserts the rule reports exactly that. Module rules keep theirs under `Support/Fixtures/`. Source rules keep theirs in the test.

## Code rules in the build

| Rule | Enforced by |
| --- | --- |
| A method has about 20 lines | Guideline, not enforced. `MA0051` is a suggestion for the editor. The build does not report it and never fails on it. |
| A method takes at most four parameters | `AV1561`. It covers methods, local functions and delegates, and also rejects tuple parameters. It does not check lambdas. |
| A class has at most seven dependencies | `AV1561` allows a constructor seven parameters. |
| One type per file, named after it | `MA0048` |
| No nested types | `NestedTypeTests`. No adopted analyzer reports every nested type. |
| Production code takes time from an injected `TimeProvider` | `ClockReadTests`. It reports clock properties, `Stopwatch`, `Environment.TickCount`, `Thread.Sleep`, and delays, timers and timeouts without a provider. It always reports `CancelAfter`, because the call does not show its clock. Pass the delay and the provider to the `CancellationTokenSource` constructor instead. Aliases and static usings are resolved. It does not see reflection, SQL, other library calls that use a clock inside, such as `Guid.CreateVersion7()`, `HttpClient.Timeout` or `SemaphoreSlim.Wait`, or a delay whose argument type is unknown to the test, such as an Aspire type in the AppHost. |
| Log only through source-generated messages with PascalCase names | `CA1848`, `CA2254` and `CA1727`. One class per area is checked in review. |
| What a person writes reaches no log and no trace | `PrivateTextTests`. It sends marked text through every endpoint that takes some and searches all log lines and spans. Extend it with each new endpoint that takes text. |
| Warnings are errors and nullable is on | `../../Directory.Build.props` |
| Package versions are pinned in one place | `../../Directory.Packages.props`. `[x.y.z]` accepts that version only. The Aspire packages carry no brackets, because Aspire's own tooling rejects a range. |
| A module uses another module only through its `Contracts` | `ModuleBoundaryTests` |
| Only the `Contracts` and the registration class of a module are public | `PublicSurfaceTests` |
| Inside its module, `Contracts` uses only `Contracts` | `ContractsDependencyTests` |
| Every type of a module, integration or shared project sits under the namespace named after its assembly | `AssemblyNamespaceTests`. The other rules find them by namespace, so this one closes the gap. |
| `Domain` uses no framework type, only `System`, `SharedKernel` and module types | `DomainDependencyTests` |
| `SharedKernel` uses no module and no framework | `SharedKernelTests` |
| Inside its module, `Domain` uses only `Domain` and `Contracts` | `DomainDependencyTests` |
| Inside its module, `Application` never uses `Infrastructure` | `ApplicationDependencyTests` |
| No module uses an integration | `IntegrationDependencyTests` |
| An integration uses only the ports meant for it, and the value objects and contracts of a module | `IntegrationDependencyTests` |
| The rules see every module and integration | `ModuleDiscoveryTests` and `IntegrationDependencyTests` fail when the host does not reference a project under `Modules/` or `Integrations/` |
| A module maps tables only in its own schema | `SchemaAccessTests` |

[CodeRules.globalconfig](CodeRules.globalconfig) makes `AV1561`, `MA0048` and the logging rules fail the build, keeps `MA0051` as a suggestion and switches every other rule of the two third-party analyzers off. The limits apply to production and test code. Analyzers skip generated code.

The remaining [code rules](../../AGENTS.md#code-rules) need judgement and are checked in review. That includes whether a constructor takes only injected dependencies. A command may share a file with its handler, but `MA0048` rejects that today. Configure `MA0048.mode` when the first command arrives.

## Packages and licenses

Versions are in `../../Directory.Packages.props`. Each license was read from the package's own repository in December 2026.

| Package | License | Use |
| --- | --- | --- |
| [Meziantou.Analyzer](https://github.com/meziantou/Meziantou.Analyzer) | MIT | Analyzer for method length and file names |
| [CSharpGuidelinesAnalyzer](https://github.com/bkoelman/CSharpGuidelinesAnalyzer) | Apache-2.0 | Analyzer for parameter counts |
| [xunit.v3](https://github.com/xunit/xunit) | Apache-2.0 | Test framework |
| [Microsoft.AspNetCore.Mvc.Testing](https://github.com/dotnet/aspnetcore) | MIT | In-memory host for the integration tests |
| [TngTech.ArchUnitNET](https://github.com/TNG/ArchUnitNET) | Apache-2.0 | Type dependencies for the architecture tests |
| [Microsoft.CodeAnalysis.CSharp](https://github.com/dotnet/roslyn) | MIT | Parser and symbol lookup for the nested type and clock tests |
| [Microsoft.Extensions.DependencyInjection.Abstractions](https://github.com/dotnet/dotnet) | MIT | Lets an integration register its services |
| [Microsoft.Extensions.Hosting.Abstractions](https://github.com/dotnet/dotnet) | MIT | Lets a module run background work |
| [Microsoft.EntityFrameworkCore](https://github.com/dotnet/efcore) | MIT | Persistence, migrations and the `dotnet-ef` tool |
| [Npgsql.EntityFrameworkCore.PostgreSQL](https://github.com/npgsql/efcore.pg) | PostgreSQL | EF Core provider for PostgreSQL. The license is permissive, like MIT. |
| [Aspire.Hosting](https://github.com/microsoft/aspire) | MIT | Local startup. Four packages: AppHost, Dotnet, JavaScript and PostgreSQL. |
| [OpenTelemetry](https://github.com/open-telemetry/opentelemetry-dotnet) | Apache-2.0 | Logs, metrics and traces. Four packages. |
| [YamlDotNet](https://github.com/aaubry/YamlDotNet) | MIT | Not used directly. Aspire 17.0.2 brings in 18.1.0, which has advisory GHSA-r5w3-c3gf-w53h. The AppHost lifts it to 18.1.2. Remove it when Aspire ships the fix. |
| [Testcontainers.PostgreSql](https://github.com/testcontainers/testcontainers-dotnet) | MIT | PostgreSQL container for the integration and trial tests |
| [dotnet-stryker](https://github.com/stryker-mutator/stryker-net) | Apache-2.0 | [Mutation testing](../../AGENTS.md#mutation-testing). A local tool, pinned in [`dotnet-tools.json`](../../dotnet-tools.json). |
| [WolverineFx](https://github.com/JasperFx/wolverine) | MIT | Only the [workflow runtime trial](../../trials/WorkflowRuntime/README.md). Three packages. |

# Backend

[Architecture](../../docs/ARCHITECTURE.md#module-layout) · [Code rules](../../AGENTS.md#code-rules) · [Commands](../../AGENTS.md#verification) · [Tasks](../../openspec/changes/bootstrap-local-stack/tasks.md#api)

One ASP.NET Core host and its modules. Build it with the .NET 10 SDK, the current LTS.

## Layout

- `OpenSDLC.Api/` is the host. It answers `GET /health` with `{"status":"healthy"}` and references every module. `dotnet run` listens on `http://localhost:5000`, set in `Properties/launchSettings.json`. Pass `--urls` to change it.
- `Modules/<Module>/` holds one project per module. Only `Contracts` is public. Projects is the first module and has no features yet.
- `../../tests/Integration/` calls the host in memory and holds its own copy of the health contract, so a changed constant fails a test. `../../tests/Architecture/` checks the module rules and holds the deliberate violations under `Support/Fixtures/`. `StrayModule` there is a project of its own, because its rule is about assemblies.
- `../../global.json` pins the SDK to the .NET 10 line. Any 10.0 SDK works and a newer major version is refused. It also selects the Microsoft Testing Platform runner, which xunit v3 needs on SDK 10.

Set `DOTNET_CLI_TELEMETRY_OPTOUT=1` to stop the .NET CLI and the test runner from sending usage data to Microsoft.

## Code rules in the build

| Rule | Enforced by |
| --- | --- |
| A method has about 20 lines | Guideline, not enforced. `MA0051` is a suggestion for the editor. The build does not report it and never fails on it. |
| A method takes at most four parameters | `AV1561`. It covers methods, local functions and delegates, and also rejects tuple parameters. It does not check lambdas. |
| A class has at most seven dependencies | `AV1561` allows a constructor seven parameters. |
| One type per file, named after it | `MA0048` |
| No nested types | `NestedTypeTests`. No adopted analyzer reports every nested type. |
| Warnings are errors and nullable is on | `../../Directory.Build.props` |
| Package versions are pinned in one place | `../../Directory.Packages.props`. `[x.y.z]` accepts that version only. |
| A module uses another module only through its `Contracts` | `ModuleBoundaryTests` |
| Only the `Contracts` of a module are public | `ModuleBoundaryTests` |
| Every type of a module sits under the namespace named after its assembly | `ModuleBoundaryTests`. The other module rules find a module by namespace, so this one closes the gap. |
| `Domain` uses no framework type, only `System` and module types | `DomainDependencyTests` |
| Inside its module, `Domain` uses only `Domain` and `Contracts` | `DomainDependencyTests` |
| The rules see every module | `ModuleDiscoveryTests` fails when the host does not reference a project under `Modules/` |

[CodeRules.globalconfig](CodeRules.globalconfig) makes `AV1561` and `MA0048` fail the build, keeps `MA0051` as a suggestion and switches every other rule of the two analyzers off. The limits apply to production and test code. Analyzers skip generated code.

The remaining [code rules](../../AGENTS.md#code-rules) need judgement and are checked in review. That includes whether a constructor takes only injected dependencies. A command may share a file with its handler, but `MA0048` rejects that today. Configure `MA0048.mode` when the first command arrives.

The schema access test from [ADR 0014](../../docs/adr/0014-module-structure.md) waits for the first database in [task 3.1](../../openspec/changes/bootstrap-local-stack/tasks.md#local-startup).

## Packages and licenses

Versions are in `../../Directory.Packages.props`. Each license was read from the package's own repository in December 2026.

| Package | License | Use |
| --- | --- | --- |
| [Meziantou.Analyzer](https://github.com/meziantou/Meziantou.Analyzer) | MIT | Analyzer for method length and file names |
| [CSharpGuidelinesAnalyzer](https://github.com/bkoelman/CSharpGuidelinesAnalyzer) | Apache-2.0 | Analyzer for parameter counts |
| [xunit.v3](https://github.com/xunit/xunit) | Apache-2.0 | Test framework |
| [Microsoft.AspNetCore.Mvc.Testing](https://github.com/dotnet/aspnetcore) | MIT | In-memory host for the health test |
| [TngTech.ArchUnitNET](https://github.com/TNG/ArchUnitNET) | Apache-2.0 | Type dependencies for the architecture tests |
| [Microsoft.CodeAnalysis.CSharp](https://github.com/dotnet/roslyn) | MIT | Parser for the nested type test |

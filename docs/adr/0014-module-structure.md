# Structure modules and ports

**ADR 0014 · Proposed** · [All ADRs](README.md) · [Module layout](../ARCHITECTURE.md#module-layout) · [Code rules](../../AGENTS.md#code-rules) · [Evidence plan](../../openspec/changes/bootstrap-local-stack/tasks.md#api)

- **Decision** — Each module exposes only `Contracts` to other modules, and one registration class at its root to the host. Its `Domain`, `Application` and `Infrastructure` stay internal. The module that needs an external system owns the port. `Integrations` only implements ports. Only a pure projection, such as Boards, may skip `Domain` and `Application`.
- **Why** — Approval and execution rules hold only if other code cannot reach their tables or types. Projects split by layer let any handler call any repository. Ports keep OpenCode, OpenShell and Git replaceable by fakes. One layout for every module would add empty layers to a projection such as Boards.
- **Check** — With the first production code, add architecture tests for module references, schema access and a framework-free domain. Give each rule a deliberate violation that proves its detector fires.

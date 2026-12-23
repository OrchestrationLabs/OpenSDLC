# Why start with one .NET application?

**ADR 0001 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Scenarios](../../openspec/changes/review-local-change/specs/local-review/spec.md)

- **Decision** — Start with one ASP.NET Core host. Each module owns its schema and exposes an API. Run live agents and repository tests separately.
- **Why** — One app keeps module calls local. Choosing Temporal adds a separate workflow service. An outage affects every module, and shared tables could bypass approval checks.
- **Check** — Trace a confirmed command, inspect database writes and restart during review. Split workers only if queue delays or isolation requirements justify it.

# Why start with one .NET application?

**ADR 0001 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Tests](../ROADMAP.md#acceptance-checks)

- **Decision** — Start with one ASP.NET Core host. Each module owns its schema and exposes an API. Run agents and tests separately.
- **Why** — One deployment avoids network failures between services. An outage affects every module, and shared tables could bypass approval checks.
- **Check** — Trace a card move, inspect database writes and restart during review. Split workers only if queue delays or isolation requirements justify it.

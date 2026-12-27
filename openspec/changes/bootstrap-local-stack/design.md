# Local development

## Context

Follow the [proposed layout](../../../docs/ARCHITECTURE.md#components) and [module layout](../../../docs/ARCHITECTURE.md#module-layout). The API and UI can ship in separate PRs.

## Decisions

- Start with one ASP.NET Core host. Add modules as needed and test the first boundary.
- Use a stub for the typed React client until the health endpoint is ready.
- Let Aspire start the API, UI and PostgreSQL. Keep local secrets outside Git.
- CI builds both apps without deploying them. Use a fake agent for the offline check.

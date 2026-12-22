# Why start with one .NET application?

**ADR 0001 · Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

**Deploy one ASP.NET Core application and give each module a clear responsibility.**

## What happens when a card moves?

A developer moves PAY-42 into Research. Boards checks the card revision, Governance checks whether research is allowed, and Execution schedules the assignment. If the application closes halfway through, the developer needs to know whether the assignment started.

## How it would work

Keep those modules and a background dispatcher in one ASP.NET Core host. Each module owns its PostgreSQL schema. A module calls another module through its public interface. It cannot update the other module's tables directly.

Save work that must survive a restart before the dispatcher acts on it. Run the coding agent and its tests separately under the [workspace restrictions](0006-workspace-isolation.md). Sharing the application process never gives the agent access to the database.

## What we give up

Separate services could scale independently, but would introduce network failure cases before we can demonstrate the first card. A shared data model would be quicker to start, but could let a board update bypass an approval check. With one host, an outage interrupts every module. Durable state limits the damage.

## How to decide

Trace one move from the board to a scheduled assignment. Check dependencies and database writes for ownership violations. Restart during review and recover the same run. Measure queue delays and resource contention. Revisit a separate worker if measured demand or isolation requirements justify independent deployment.

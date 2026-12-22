# How does a workflow wait through a restart?

**ADR 0002 · Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

**Try Elsa with PostgreSQL to remember where work paused.**

## The problem

PAY-42 is waiting for someone to review plan v2. The developer closes OpenSDLC for the night. A teammate also changes the board template. On reopening the app, the original run must still show v2 and follow its original route.

## How it would work

1. Save the workflow version chosen when the run starts. Translate its stages into Elsa activities through an adapter.
2. At review time, persist an Elsa bookmark in PostgreSQL. A bookmark identifies the point where execution can continue. Link it to the OpenSDLC run and review request. Show the approval button only when the wait is saved.
3. When the [matching decision](0005-human-in-the-loop.md) arrives, store the decision and a pending instruction to resume in one transaction. A background worker delivers that instruction.
4. If delivery repeats, check whether the wait was already consumed before doing any more work. Keep Elsa's internal IDs inside the adapter.

## What we give up

A custom state machine would give us direct control, but we would have to implement and maintain saved waits, recovery and upgrades. A separate workflow service adds another process to local setup. Elsa introduces its own database and version compatibility requirements.

## How to decide

Pause on v2, publish a different workflow version, restart and submit the same approval twice concurrently. Require one continuation on the original workflow and one implementation start. If the adapter cannot restore the original version, revisit the engine choice. An interrupted outbound agent call requires a [separate recovery check](0003-opencode-integration.md).

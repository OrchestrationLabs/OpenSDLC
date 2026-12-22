# Can a team switch agent runtimes without rebuilding its board?

**ADR 0004 · Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

**Save what a stage requires and check what the chosen runtime can do.**

## The problem

The implementation stage needs a writer that can return a patch and stop on cancellation. A second runtime may generate code but lack a reliable cancellation mechanism. The operator needs to learn that before any edits start.

## How it would work

A stage references an [agent profile](../AGENT_PROFILES.md) and required capabilities. Resolve that profile to a concrete runtime, model, tools and settings. Save the selected versions for the run. The adapter translates provider events into OpenSDLC events and records redacted diagnostics separately.

If a required capability is missing, block dispatch and identify the gap. If an optional tool is missing, show the limitation and continue only when the remaining configuration is valid. Switching the profile for a new run does not change an active one.

## What we give up

Putting provider requests directly in a card is easy for one integration but makes saved workflows dependent on that API. A single interface that assumes identical support would hide differences. Explicit capabilities require a support matrix and tests for each adapter.

## How to decide

Run the same definition with a fake and a restricted OpenCode session. Compare final states and artifact contracts. Remove required cancellation support from the fake. Verify zero dispatches and a clear reason. Test a second real provider before claiming portability.

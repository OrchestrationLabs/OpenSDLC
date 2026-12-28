# Start the local stack

Start **API** and **UI** in parallel. Link the tasks you pick in your PR.

## API

- [x] 1.1 Create a .NET 10 solution, ASP.NET Core health endpoint and test project. Define module ownership and test the first boundary with an [architecture test](../../../docs/adr/0014-module-structure.md) and a deliberate violation. Enforce the [code rules](../../../AGENTS.md#code-rules) in the build with analyzers, warnings as errors and central package versions. Record the chosen analyzers and their licenses. The schema access test moves to 3.1, where the first database arrives.
- [x] 1.2 Document and verify build, test and health check commands from a clean checkout. Replace the placeholder in the [verification section](../../../AGENTS.md#verification) with them.

## UI

- [x] 2.1 Create a React and TypeScript app with Vite. Show API connectivity through a typed client. Use a stub until the API is ready. Add the lint rule that limits a feature to `shared/` and another feature's `api/`, with a deliberate violation.
- [x] 2.2 Document startup, type checking and build commands. Demonstrate connected and unavailable states.
- [ ] 2.3 With the second endpoint, add one API client under `shared/api` that owns the base URL, JSON, timeouts, cancellation and error details. Each feature keeps a small `<feature>Api.ts` on top of it. Choose the stub at build time so production bundles drop it.
- [ ] 2.4 With the second page, add a router that loads each page on demand and one `routes.ts` that holds every URL. Reload once when a page asks for a chunk of an older build.
- [x] 2.5 With the build artifacts of 4.2, read the API address at startup so one build serves any environment. Validate the value at load.

## Local startup

After API and UI, work on startup and CI in parallel.

- [x] 3.1 Add Aspire AppHost and service defaults. Connect the UI, API and PostgreSQL. Apply the first EF Core migration without committing secrets. Add the schema access [architecture test](../../../docs/adr/0014-module-structure.md) deferred from 1.1, with a deliberate violation. Point the UI dev proxy at the API and delete the UI's development stub default.
- [ ] 3.2 Have a second developer start everything with one documented command, write and read a record, restart the app and read it again. Stop and start the API and confirm the UI shows the outage and the recovery.

## CI

- [ ] 4.1 Run backend tests, frontend type checks, both builds, documentation checks and strict OpenSpec validation on PRs. Verify a passing run and a deliberately failing check.
- [x] 4.2 Produce versioned build artifacts on main without deploying or calling paid providers.
- [x] 4.3 Add the [offline smoke test](../../specs/offline-agent/spec.md) when available. Run it without credentials. The backend job runs it with the unit tests.

## Test suite

Add each check with the task that first needs it.

- [x] 5.1 Before the first timeout or deadline, add an architecture test that fails when code reads the system clock directly. Time comes from an injected `TimeProvider`. Include a deliberate violation and add the rule to the [code rules](../../../AGENTS.md#code-rules).
- [x] 5.2 With the first contract beyond health, commit a snapshot of every HTTP contract. A changed contract fails a test until the snapshot is regenerated, and the diff lists what to check in the UI types. Retire it once the UI types are generated from the API.
- [x] 5.3 Check in the documentation checks that 4.1 runs: relative links and anchors resolve, every ADR file has one index row and ADR numbers are unique. Prove each with a deliberate break.
- [x] 5.4 With 3.1, run the integration tests against one shared PostgreSQL container per run. Start the real host in memory and replace only outside transports with stubs. Document that Docker must be running.
- [ ] 5.5 When container or Compose files exist, test them: ports published only on loopback, pinned image versions, no literal secrets and non-root users. Prove each with a deliberate break.

Phase 0 finishes with the [two-column walkthrough](../review-local-change/tasks.md). The fake runs in process without an agent sandbox.

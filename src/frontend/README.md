# OpenSDLC UI

[Project overview](../../README.md) · [Tasks](../../openspec/changes/bootstrap-local-stack/tasks.md#ui) · [Module layout](../../docs/ARCHITECTURE.md#module-layout) · [Code rules](../../AGENTS.md#code-rules)

React, TypeScript and Vite. Start a run, follow it on a board with two columns, answer the agent and approve its plan. Another page shows whether the API is reachable. Every other page needs [sign-in](#sign-in). Drag and drop and shadcn/ui come with later tasks.

## Commands

Use Node.js 26, the current LTS. [`.node-version`](.node-version) names the release. Run every command from `src/frontend`. `npm ci` refuses an older Node.

| Step | Command | Result |
| --- | --- | --- |
| Install | `npm ci` | Installs the pinned versions from `package-lock.json`. |
| Start with the API | `dotnet run --project src/backend/OpenSDLC.AppHost` from the repository root | Starts PostgreSQL, the API and this UI on <http://localhost:5173>. See [run everything](../backend/README.md#run-everything). |
| Start alone | `npm run dev` | Serves <http://localhost:5173> with reload. Every page needs an API on the proxy target. |
| Type check | `npm run typecheck` | Checks `src`, `tests` and the config files in strict mode. |
| Lint | `npm run lint` | Fails on any error or warning. |
| Test | `npm test` | Runs the unit and component tests once. |
| Mutation test | `npm run mutation` | Changes the code under `rules/` and reports what no test notices. See [mutation testing](../../AGENTS.md#mutation-testing). |
| Mutation test of changes | `npm run mutation:changed` | The same, but reuses the last run for everything that did not change. |
| Build | `npm run build` | Type checks, then writes `dist/`. |
| Serve the build | `npm run preview` | Serves `dist/` on <http://localhost:4173>. |

## Sign in

The API creates a secret for this installation on its first start. Print it, then paste it into the sign-in page:

```sh
cat ~/.opensdlc/operator-secret
```

- On Linux and macOS only your user account can read the file. The API does not start when other users may open it.
- On Windows the folder decides who can read it. Your user folder keeps other users out, but not administrators. Choose a private folder if you move the file.
- The API logs where the file is, never what it holds.
- The setting `OperatorSecretFile` of the API names another file, for example as an environment variable.
- To replace the secret, delete the file and restart the API.
- A session lasts 12 hours. It ends earlier when you press **Sign out** or the API restarts.
- The API takes five attempts a minute. After that, wait a minute.

## Configuration

The [API contracts](../backend/README.md#runs) have a [snapshot](../../tests/Integration/Api/http-contracts.txt). When it changes, check the types under `src/features/<name>/api/`. Each feature holds its paths there, such as [`runEndpoints.ts`](src/features/runs/api/runEndpoints.ts).

| Variable | Default | Purpose |
| --- | --- | --- |
| `VITE_API_CLIENT` | `http` | `http` calls the API. `stub` answers from a script without a request. Any other value means `http`. |
| `API_PROXY_TARGET` | `http://localhost:5000` | Where `npm run dev` and `npm run preview` forward `/api`. The prefix is removed, so the API receives `/health`. The AppHost sets it to the API it started. |

- Set a variable on the command line or in an untracked `.env.development.local`. `VITE_API_CLIENT` is fixed at build time, and a build for the API holds no stub code.
- The proxy keeps requests on one origin, so the API needs no CORS change. It passes the `Host` header on, because the API accepts a write only when `Origin` names the same host. It also closes an event stream when the API goes away. Without that the page would notice only after 40 silent seconds.
- The defaults live in [`configSettings.ts`](src/shared/config/configSettings.ts) and [`vite.config.ts`](vite.config.ts).

### API address

The UI reads the API address from `/config.json` each time the page loads, so one build serves any environment. The build copies the file from [`public/config.json`](public/config.json). For another environment, edit `dist/config.json`. No rebuild is needed.

```json
{
  "apiBaseUrl": "/api"
}
```

- **Valid** — A path on the same origin such as `/api`, or an `http` or `https` URL. The browser then asks for `/api/health`. Trailing slashes are ignored.
- **Not valid** — Anything else, including credentials, a query, a fragment or whitespace. A missing file or setting counts too: there is no hidden fallback. The page shows **Configuration error** and does not call the API.
- `/api` needs a server that routes it to the API without the prefix. A server in between must keep the `Host` header. A URL on another origin does not work: the API allows no CORS and refuses a write from another origin.
- Every visitor can read this file. Never put a secret in it.
- For local development keep `/api` and set `API_PROXY_TARGET`.

### Content Security Policy

The build writes a policy into `dist/index.html`. The page may load and call only its own origin, and it may hold no inline script or style. [`contentSecurityPolicy.ts`](vite/contentSecurityPolicy.ts) holds the policy.

- A server that hosts `dist/` must also send this header with the page. It keeps another site from showing the page in a frame and tricking the operator into a click. Browsers ignore this rule inside a page.

```text
Content-Security-Policy: frame-ancestors 'none'
```

- `npm run dev` and `npm run preview` send that header. The policy itself is only in the build, because the development server needs an inline script.

## Build artifact

After the checks pass on `main`, [CI](../../CONTRIBUTING.md#ci) keeps `dist/` for seven days as the workflow artifact `opensdlc-ui-<version>`. `version.txt` inside holds the version, which names the commit. The [API artifact](../backend/README.md#build-artifact) of the same run carries the same version.

## Pages

| Address | Page |
| --- | --- |
| `/` | Start a run. |
| `/runs/<id>` | The run as a card on the board, and its conversation across all stages. Answer the open question, add a note or approve the plan. |
| `/connectivity` | Whether the API is reachable. |

[`routes.ts`](src/shared/routes.ts) holds every address. The browser loads a page's code when it is first opened. When that code is missing because a newer build replaced it, the page reloads once.

- A heading divides the conversation by stage and says how the stage ended. A stage that the card has left folds to that line. Press its name to open it.
- The conversation follows new messages only while you are at its end. Otherwise it stays where you read and shows **New messages**.
- The question or plan that waits stays above the text field. A link beside the status of the run leads to it.
- The label of the text field says who receives the text: **To: Planning agent** for an answer, **Note on Run …** for a note, which no agent receives.
- The conversation arrives over one event stream. An entry that arrives twice shows once, and a gap is fetched again.
- When the connection drops, the page says so and reconnects. It waits up to 2 seconds before the first try and longer after each failure, up to 30 seconds. **Connect now** tries at once. When the API no longer knows the run, it says that the run is gone.
- The API sends a heartbeat on a quiet stream. After 40 seconds without any event the page treats the connection as lost.
- When the API sends a message that the page cannot read, the conversation stops there with an error and keeps what it has. **Connect now** asks for that message again.
- The sign-in form takes the place of a page that needs a session, at the same address. When a session expires, the page stays loaded behind the form and keeps its unsent text.
- **Remove run** appears on a finished run and asks again before it deletes the conversation. That makes room in the API for another run. No page lists the runs, so open a finished one by its address.
- A text stays in its field until the API takes it. Sending the same text again repeats its id, so nothing is stored twice.
- A text keeps what it was written for. When its question closes or the card leaves its stage, the page says so, and the operator chooses whether to send it as a note to the current stage.
- The card stands in the current stage and shows one status. **Read Planning** goes to that stage in the conversation and does not move the card.
- **Approve revision 2** is the only control that approves a plan. It appears when the agent has finished the plan. A refusal shows its reason and the card stays. If the connection is down, the page says that the plan is approved and that the card will follow.
- The card, the conversation, the open question and the plan to approve show a hidden character as a code, such as `[U+202E]`. That covers control characters, invisible ones, those that change the direction of text, and every space but the plain one. Line breaks and tabs stay. Some emoji and scripts such as Persian use such characters rightly, and they show codes too. Only the display changes: the approval names a revision, and the agent gets the stored text. Letters that merely look alike are not marked.
- A question, plan or patch over the [limit of the API](../backend/README.md#runs) never appears. The conversation says why it was refused.
- The filters **All**, **Plan**, **Changes** and **Activity** and the choice of a stage only hide entries. No message approves a plan.

## Calling the API

[`createApiClient.ts`](src/shared/api/createApiClient.ts) owns the base address, JSON, the five-second timeout, the words of a refusal and the CSRF token of every write. It tells the [session feature](src/features/session) when the API answers that no session is open. It returns a result and never rejects. A feature adds a small typed client on top.

The health and run clients check the shape of every reply, and the run client checks every event of the stream. A reply of another shape is a failure like any other, so the page shows it and offers another try. The checks of a run are in [`runShapes.ts`](src/features/runs/api/runShapes.ts). Change them with its types. The session client does not check its replies yet. The event stream uses the browser's `EventSource`, and [`followThread.ts`](src/features/runs/api/followThread.ts) decides when to reconnect.

## See each connectivity state

Open `/connectivity`.

| State | How to reach it | What the page shows |
| --- | --- | --- |
| Loading | Reload on a slow connection | **Loading…** from `index.html`, until the configuration arrives. |
| Connected | Start with the API | **Connected**. |
| Unavailable | Stop the API, or run `npm run dev` with no API running, then press **Check again** | **Unavailable**, the reason and a **Retry** button. |
| Connected again | Start the API, then press **Retry** | **Connected**. |
| Configuration error | Set `apiBaseUrl` in `public/config.json` to `localhost:5000`, then reload | **Configuration error** and how to fix it. Undo the edit afterwards. |
| Connected, stub | `VITE_API_CLIENT=stub npm run dev` | **Connected (stub)** and a note that no request reached the API. |

- The result sits in a `role="status"` region, so a screen reader announces each change.
- Press Tab to reach the button, then Enter or Space. It stays in place and keeps focus through a retry. It reads **Retry** when unavailable and **Check again** otherwise.
- The page checks on load and on each button press. It does not poll.
- A check gives up after five seconds, also when the answer has started but not finished.

## Layout

```text
src/
  app/                  composition root
  features/<name>/      api, components, hooks, pages, rules
  shared/               code with no feature knowledge: API client, configuration, addresses, theme
tests/                  mirrors src, plus support/ and lint/
eslint/                 the project's own lint rule
vite/                   the project's own build step: the Content Security Policy
```

`rules/` holds pure functions that read a conversation, such as which plan waits for approval or where a stage starts. They use no React.

Imports point one way, and lint enforces it.

| Layer | May import |
| --- | --- |
| `app/` | Anything. It wires features together. |
| `features/<name>/` | Its own folders, `shared/` and another feature's `api/`. |
| `shared/` | Only `shared/`. |

Add a new capability as a new feature folder. Tests replace every external call with a fake from `tests/support/` or with a stub client. Files named `*.test.tsx` run in jsdom. Files named `*.test.ts` run in Node.

## Look

The pages follow the [board picture](../../docs/assets/board.svg) of the project overview, in a dark and a light variant.

- [`theme.css`](src/shared/theme/theme.css) holds every colour. A component uses a variable from it, never a colour of its own. Text keeps a contrast of at least 4.5 to 1 in both variants.
- [`controls.css`](src/shared/theme/controls.css) styles buttons, fields and panels. `data-primary` marks the one button the page waits for.
- A colour never stands alone. Each status and each patch line also says it in text.

## Lint rules

| Rule | Limit |
| --- | --- |
| `opensdlc/import-boundaries` | The import directions in the table above. |
| `max-params` | Four parameters. |

Method length is a review guideline of about 20 lines. Lint does not enforce it.

Each rule has a deliberate violation under `tests/lint/fixtures/`, one per forbidden import direction. The normal lint run skips that folder. `npm test` lints the fixtures and fails unless every violation is reported. To see the errors yourself:

```sh
npx eslint --no-ignore tests/lint/fixtures
```

It exits with code 1 and reports five errors.

The boundary rule in [`importBoundaries.js`](eslint/importBoundaries.js) resolves relative imports only. Teach it any path alias such as `@/` before adding one.

## Versions

Every version in `package.json` is exact. Use the latest LTS of Node.js and the latest stable release of each package that the rest of the toolchain supports.

[`@stryker-mutator/core` and `@stryker-mutator/vitest-runner`](https://github.com/stryker-mutator/stryker-js) run the mutation tests. Both are Apache-2.0 and come from the Stryker team.

TypeScript stays on 6.0.3 although 7.1.2 is out, because `typescript-eslint` 8.77.0 supports TypeScript below 6.1 only. Move up when the lint tooling allows.

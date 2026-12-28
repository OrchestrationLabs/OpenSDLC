# OpenSDLC UI

[Project overview](../../README.md) · [Tasks](../../openspec/changes/bootstrap-local-stack/tasks.md#ui) · [Module layout](../../docs/ARCHITECTURE.md#module-layout) · [Code rules](../../AGENTS.md#code-rules)

React, TypeScript and Vite. One page shows whether the API is reachable. The board, shadcn/ui and routing come with later tasks.

## Commands

Use Node.js 26, the current LTS. [`.node-version`](.node-version) names the release. Run every command from `src/frontend`. `npm ci` refuses an older Node.

| Step | Command | Result |
| --- | --- | --- |
| Install | `npm ci` | Installs the pinned versions from `package-lock.json`. |
| Start with the API | `dotnet run --project src/backend/OpenSDLC.AppHost` from the repository root | Starts PostgreSQL, the API and this UI on <http://localhost:5173>. See [run everything](../backend/README.md#run-everything). |
| Start alone | `npm run dev` | Serves <http://localhost:5173> with reload. The page shows **Unavailable** unless an API runs on the proxy target. |
| Type check | `npm run typecheck` | Checks `src`, `tests` and the config files in strict mode. |
| Lint | `npm run lint` | Fails on any error or warning. |
| Test | `npm test` | Runs the unit and component tests once. |
| Build | `npm run build` | Type checks, then writes `dist/`. |
| Serve the build | `npm run preview` | Serves `dist/` on <http://localhost:4173>. |

## Configuration

The API contract is `GET /health`, which answers HTTP 200 with `{"status":"healthy"}`. The path and the expected values are constants in [`healthEndpoint.ts`](src/features/health/api/healthEndpoint.ts).

| Variable | Default | Purpose |
| --- | --- | --- |
| `VITE_API_CLIENT` | `http` | `http` calls the API. `stub` answers connected without a request. Any other value means `http`. |
| `API_PROXY_TARGET` | `http://localhost:5000` | Where `npm run dev` and `npm run preview` forward `/api`. The prefix is removed, so the API receives `/health`. The AppHost sets it to the API it started. |

- Set a variable on the command line or in an untracked `.env.development.local`. `VITE_API_CLIENT` is fixed at build time.
- The proxy keeps requests on one origin, so the API needs no CORS change.
- The defaults live in [`apiSettings.ts`](src/shared/config/apiSettings.ts) and [`vite.config.ts`](vite.config.ts).

### API address

The UI reads the API address from `/config.json` each time the page loads, so one build serves any environment. The build copies the file from [`public/config.json`](public/config.json). For another environment, edit `dist/config.json`. No rebuild is needed.

```json
{
  "apiBaseUrl": "/api"
}
```

- **Valid** — A path on the same origin such as `/api`, or an `http` or `https` URL. The browser then asks for `/api/health`. Trailing slashes are ignored.
- **Not valid** — Anything else, including credentials, a query, a fragment or whitespace. A missing file or setting counts too: there is no hidden fallback. The page shows **Configuration error** and does not call the API.
- `/api` needs a server that routes it to the API without the prefix. A URL on another origin needs CORS in the API, which it does not allow yet.
- Every visitor can read this file. Never put a secret in it.
- For local development keep `/api` and set `API_PROXY_TARGET`.

## Build artifact

After the checks pass on `main`, [CI](../../CONTRIBUTING.md#ci) keeps `dist/` for seven days as the workflow artifact `opensdlc-ui-<version>`. `version.txt` inside holds the version, which names the commit. The [API artifact](../backend/README.md#build-artifact) of the same run carries the same version.

## See each state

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
  features/<name>/      api, components, hooks, pages
  shared/               code with no feature knowledge
tests/                  mirrors src, plus support/ and lint/
eslint/                 the project's own lint rule
```

Imports point one way, and lint enforces it.

| Layer | May import |
| --- | --- |
| `app/` | Anything. It wires features together. |
| `features/<name>/` | Its own folders, `shared/` and another feature's `api/`. |
| `shared/` | Only `shared/`. |

Add a new capability as a new feature folder. Tests replace every external call with a fake from `tests/support/` or with the stub client. Files named `*.test.tsx` run in jsdom. Files named `*.test.ts` run in Node.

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

TypeScript stays on 6.0.3 although 7.1.2 is out, because `typescript-eslint` 8.77.0 supports TypeScript below 6.1 only. Move up when the lint tooling allows.

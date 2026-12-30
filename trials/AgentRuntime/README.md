# Agent runtime trial

[ADR 0004](../../docs/adr/0004-provider-agnostic-agent-runtime.md) · [Scenarios](../../openspec/changes/integrate-opencode-runtime/specs/agent-session/spec.md) · [Tasks](../../openspec/changes/integrate-opencode-runtime/tasks.md)

The probes drive a real OpenCode server through its HTTP API. **The model is always a [fake](Support/FakeModel)**, so every result shows what OpenCode does and nothing about a model. This is trial code. Nothing under `src/` may reference it, and it is not in the solution. A [CI workflow of its own](../../.github/workflows/agent-runtime-trial.yml) runs it on a pull request that changes it, and by hand.

## Reproduce

You need Linux, the .NET 10 SDK, npm and Git. From the repository root:

```sh
dotnet test --project trials/AgentRuntime
```

The first run downloads OpenCode with `npm ci` and runs no install script. A run takes about 75 seconds. Add `--output Detailed` to see the counts of the race and the repeated requests. **A green test means that the observation was seen again, not that OpenCode did well.** Several tests pin down a shortcoming.

## Verdict

**OpenCode can be the first runtime, with conditions.** Streaming, questions, input during work, denial and rejoining by ID work. It cannot pause, and five things need a guard outside OpenCode: the number of model requests, processes that outlive an abort or a crash, permissions, repeated starts, and the approved plan in a long session. The [tasks](../../openspec/changes/integrate-opencode-runtime/tasks.md#safeguards) list them.

## Result

Run on 2026-12-30 with OpenCode 1.19.6 and .NET 10 on Ubuntu 24.04, x64. The first 53 cases passed in three full runs in a row from a clean clone. All 56 then passed twice on a second computer, in a container without a network. An earlier round had one failure in three runs, which led to the finding about the [history after idle](#what-it-showed).

| Probe | Result | Evidence |
|---|---|---|
| 1. [Progress](Probes/ProgressStreamTests.cs) | **Partly** | Events arrive in order. A reconnected client misses what happened in between, even if it names its last event. The stored message has the full text. `/sync/history` returns missed steps with gapless numbers, but no text pieces. |
| 2. [Question](Probes/QuestionTests.cs) | **Works** | The matching answer reaches the model once. A second answer gets 404 and the first one stands. |
| 3. [Input during work](Probes/MidSessionInputTests.cs) | **Works** | The model sees it at its next request: after the running command, or after the running reply. The same message and part IDs sent three times count once. |
| 4. [Pause](Probes/PauseTests.cs) | **Cannot** | The API has no such call. After an abort the session takes new input, but the stopped command does not continue. |
| 5. [Abort](Probes/AbortTests.cs) | **Partly** | The shell and its child end and no further request follows. A child in its own process group survives. The reply is `true` in every case, even for an unknown session. |
| 6. [Shortening](Probes/ShorteningTests.cs) | **Not guaranteed** | The next request holds only the model's summary, so the assignment and the plan are gone unless the summary repeats them. A plan in an instructions file survives. Shortening can be turned off. |
| 7. [Tokens and cost](Probes/UsageTests.cs) | **Partly** | Reported numbers arrive. Missing numbers and missing prices both look like zero. |
| 7. [Failing provider](Probes/DroppedConnectionTests.cs) | **Unsafe** | A reply that ends early is requested again at once, without a limit. Status 429 and 500 cause six requests, 401 and 402 one. |
| 8. [Rejoin](Probes/RejoinTests.cs) | **Partly** | A new client finds the session at work. After a server restart the session is there, but interrupted work looks idle, an open question is gone and a running command goes on. |
| 8. [Repeat](Probes/RepeatTests.cs) | **Unsafe** | After a crash, a repeated message is stored once. Finished work stays finished, but interrupted work is done again. Five starts of one operation at the same moment create five sessions. |
| 9. [Permission](Probes/PermissionTests.cs) | **Works** | A rejected command leaves no trace and ends the turn. |
| 10. [Patch](Probes/PatchTests.cs) | **Partly** | A text change can be rebuilt on the base commit. OpenCode's patch does not name that commit, breaks on a binary file and is empty once the agent commits. |
| [Isolation](Probes/IsolationTests.cs) | **Partly** | With the switches below OpenCode still asks for one host, `registry.npmjs.org`. |

## What it showed

- **An early end of a stream can burn credits.** When the provider closed the response without a finish reason, OpenCode made 35 to 156 requests in six seconds, depending on the computer, and reported only `busy`. By hand it passed 300 in 17 seconds, and we saw no limit. Its [`steps` limit](https://opencode.ai/docs/agents/#max-steps), documented as a cost control, did not stop it. An abort did.
- **An abort that races with the end has three outcomes.** The message is complete, aborted, or complete with an abort error. The third came up in 5 to 11 of 30 rounds.
- **An abort can return too early.** A child that ignores the first signal still ran when the reply came, and ended seconds later.
- **Idle is not the end of the history.** In one run a further numbered step followed after the session was idle.
- **An aborted question stays open.** OpenCode accepts its answer with `true`, and nothing happens.
- **A stopped server does not stop its commands.** After a crash and after a normal stop, the command went on and changed a file while the restarted server called the session idle.
- **The agent can read OpenCode's own secrets.** An approved command sees the server password and the model key in its environment. That password opens the API that approves requests.
- **`always` reaches further than one session.** The [documentation](https://opencode.ai/docs/permissions/) limits it to "the rest of the current OpenCode session". Another session on the same server was allowed too.
- **Fixed IDs do not make a repeat harmless.** While the server runs, a repeated message counts once. After a crash during the work, the same message starts the work again and pays for it again.
- **OpenCode does not know operations.** It stores the operation ID as plain metadata, ignores a session ID chosen by the caller and creates a new session for every request.
- **There are two APIs.** The newer one under `/api` ignores the documented [`enabled_providers`](https://opencode.ai/docs/config/) and lists only OpenCode's hosted provider. Its `wait` answers "not available yet". Use the API under `/session`.
- **Seen by hand, not in a probe.** With the npm registry in reach, the server installed a package on its first request and stopped answering for many seconds. With project configuration allowed, it rewrote a tracked `opencode.json`.

## What the agent port must change

- **Start** returns the session ID. The adapter stores the operation ID in the session's metadata and looks there before it creates a session. Only one start of an operation runs at a time, because two at once both find nothing. It sends the assignment with fixed message and part IDs. That makes a repeat harmless only while the server keeps running, so after a restart it inspects the session first.
- **Inspect** by operation. An idle session whose last message has no end was interrupted. Report it as unknown.
- **Read events** cannot promise every event from the first one. The adapter rebuilds finished steps from the stored messages and numbers them itself. Live text needs its own event that may be lost.
- **Answer** gets the same 404 for a repeated and an unknown answer. The adapter tells them apart from the stored message, and checks first that the session still works.
- **Cancel** needs an outcome for "not confirmed". The adapter reads the message afterwards, and the sandbox ends the processes.
- **Add** input during work, permission requests with a decision, a failure with its type, and token use that can be unknown.
- **Add a limit** on model requests and time per assignment. The adapter counts and aborts. The gateway should enforce it too.
- **A patch** names its base commit. The adapter makes it with Git from that commit, not with OpenCode.

## How it is kept local

- **Version** — [package.json](package.json) pins `opencode-ai` 1.19.6, the `latest` npm release that day, under the MIT License. [package-lock.json](package-lock.json) holds the checksums. The Linux x64 package is `sha512-SUQS023u46+2+wMUej1Cm8VSFpHUd2c6cO4m2r7suRaCgrdIjR1iXr7ebl31xb/gHzaYS65xnj1fxRqHpzhU1A==`.
- **Environment** — OpenCode starts with only the [variables listed here](Support/OpenCode/ServerConfiguration.cs), an empty home and a throwaway repository. All keys and passwords are synthetic.
- **Updates and sharing** — `autoupdate: false`, `OPENCODE_DISABLE_AUTOUPDATE` and `share: "disabled"`. A request to share is refused.
- **Telemetry** — Its settings offer only OpenTelemetry, under `experimental` and off by default. No telemetry host was contacted.
- **Hosts** — A [proxy](Support/RefusingProxy.cs) writes down and refuses each request that leaves the machine. By default OpenCode asks for `models.opencode.ai` and `registry.npmjs.org`. `OPENCODE_DISABLE_MODELS_FETCH` stops the first. We found no switch for the second, and OpenCode works without it. A trace of the system calls in 14 probes showed connections to loopback only and no name lookup.

## Not tested

- A real model. It decides how good a summary is, whether it asks at all, and what it does with input during work.
- OpenShell, credential injection and rejoining through a sandbox.
- Subagents, MCP servers, plugins, attachments and several sessions in one repository.
- Windows, macOS and Arm. The probes skip themselves outside Linux.
- How often a cut connection is retried. The waits grow, and we stopped after the second.

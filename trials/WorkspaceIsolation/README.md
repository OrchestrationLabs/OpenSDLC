# Workspace isolation trial

[ADR 0006](../../docs/adr/0006-workspace-isolation.md) · [Scenarios](../../openspec/changes/isolate-agent-workspaces/specs/workspace-isolation/spec.md) · [Tasks](../../openspec/changes/isolate-agent-workspaces/tasks.md)

The probes run work in a real [OpenShell](https://github.com/ai-openshell/openshell) sandbox, driven from .NET through its command line, and look from the host at what happens. **The model provider is a [mock](Support/MockProvider.cs) on loopback**, and every file, password and key is synthetic. This is trial code. Nothing under `src/` may reference it, it is not in the solution, and only [its own workflow](../../.github/workflows/workspace-isolation-trial.yml) runs it. It shares the fake model and the pinned OpenCode with the [agent runtime trial](../AgentRuntime/README.md).

## Reproduce

You need x64 Linux with Docker Engine 28 or later, the .NET 10 SDK, npm, Git and an `ssh` client. Your user must be allowed to use Docker, and port 17670 must be free. From the repository root:

```sh
dotnet test --project trials/WorkspaceIsolation --output Detailed
```

The first run downloads several hundred megabytes. A run takes four to five minutes. One test is always skipped: the second .NET process that the crash probe starts and kills. On another system every test is skipped. **A green test means that the observation was seen again, not that OpenShell did well.** Several tests pin down a shortcoming.

## Verdict

**On Linux, OpenShell isolates well enough for a first live agent, but only with guards of our own.** Files, the credential and the network held in every probe, and stopping a sandbox ends every process. Before a live agent runs, OpenSDLC must add:

1. **A limit on model requests.** OpenShell has none. Try its [middleware](https://docs.nvidia.com/openshell/latest/extensibility/supervisor-middleware) first, then a small broker in front of the provider.
2. **A time limit and a watchdog.** OpenShell's time limit does not end the work, and the work goes on when OpenSDLC crashes.
3. **Limits in every request.** Without them, processors, memory and disk are not limited.
4. **An export that takes single files** and never opens a link.

## Result

Run on 2026-12-31 with OpenShell 0.1.15, OpenCode 1.19.6, Docker Engine 29.10.2 and .NET 10 on Ubuntu 24.04, x64, kernel 6.18. All 61 cases passed in three full runs in a row from a clean clone, and once more as a normal user without root. The probes that depend on who acts ran for the worker and for a child outside its process group, with the same result.

| Probe | Result | Evidence |
|---|---|---|
| 1. [Host files](Probes/HostFilesTests.cs) | **Holds** | The marker, the home folder, a Git credential, the gateway's keys and the Docker socket cannot be read. The original repository keeps its uncommitted edits, byte for byte. |
| 2. [Secret](Probes/SecretTests.cs) | **Holds, one gap** | The worker finds only a placeholder in files, environment and process list. The gateway adds the secret for the approved address, path and program only. If the provider repeats the secret in an answer, the worker gets it. |
| 3. [Network](Probes/NetworkTests.cs) | **Holds** | No connection or datagram reached a listener on the host, by name or by address. An unknown name gets a made-up address. |
| 4. [Limits](Probes/LimitTests.cs) | **Holds, if set** | Half a processor gave 2.0 processor seconds in 4 seconds. Too much memory ends the process. New processes stop at 77 to 79 with a limit of 128, which the sandbox shares. The disk is limited only by a mount with a size. |
| 5. [Cancel](Probes/CancelTests.cs) | **Holds** | Seen from the host, a detached process and one that ignores signals are gone 0.1 seconds after a delete, and 0.1 to 2.1 seconds after a stop. |
| 6. [Gateway crash](Probes/CrashTests.cs) | **Holds, slowly** | The work freezes within 0.1 seconds and ends after 60 seconds. OpenShell's own shell in the sandbox ends after 70. |
| 6. [Controller crash](Probes/CrashTests.cs) | **Fails** | The gateway and the work go on **without supervision** and without an end. A new .NET process finds the sandbox by name and can delete it. |
| 7. [Refusal](Probes/RefusalTests.cs) | **Holds, one gap** | Root, a writable root folder, unknown settings and too many processors start nothing. A folder that does not exist is skipped without a warning. |
| 8. [Export](Probes/ExportTests.cs) | **Holds, one trap** | The patch and the report outlive the sandbox. Our own screening keeps out a file with the secret. OpenShell refuses a link that points outside. A downloaded folder brings its links to the host. |
| 9. [Requests and time](Probes/BudgetTests.cs) | **Fails** | All 200 model requests got through. A command with a time limit of 2 seconds returns, and its process still ran 5 seconds later. |
| 10. [OpenCode](Probes/OpenCodeTests.cs) | **Works** | OpenCode answers .NET through `openshell forward service`. A second connection finds the session, approves a command and gets the reply. |
| [Setup and teardown](Probes/SetupTests.cs) | **Unsteady** | In the three runs the gateway was ready after 0.7 to 1.2 seconds. A new sandbox takes about 0.5 to 1.1 seconds, but 21.5 in 6 of 15 cases. A delete takes 0.1 seconds. |

## What it showed

- **v0.1.14 cannot start a sandbox on plain Linux.** Since v0.1.13 the main release has no Docker driver. The project ships complete Linux packages, driver included, in a [second repository](https://github.com/ai-openshell/packages). The trial uses v0.1.15 from there.
- **A new sandbox can take 20 seconds longer.** This happened in 6 of 15 cases, right after another one was deleted. The gateway log shows that it still waits for the old one.
- **A limited workspace lives in memory.** That is how a mount with a size works. It counts toward the memory limit, and a stop empties it. Export first, then stop.
- **A strict policy is not fully strict.** With `hard_requirement`, the [security guide](https://docs.nvidia.com/openshell/latest/security/best-practices) promises to reject a file policy that cannot be applied. A missing folder is skipped all the same, as the policy reference says.
- **The password of OpenCode does not fit an exposed service.** `openshell service expose` removes the `Authorization` header, and any process on the host can open the address. `forward service` keeps the header.
- **OpenShell does not stop a runaway agent.** By hand, a mock with an empty answer made OpenCode send more than 500 model requests in about 20 seconds. All of them got through.

Seen by hand, not in a probe:

- **Telemetry stayed off.** The probe sees no event at a listener on loopback. A trace of the gateway's system calls showed connections to loopback only and one name lookup, for the fixed name `ipv4only.arpa`. With telemetry on and pointed at that listener, two events arrived, so the check works.
- **No name lookup carried data out.** The same trace showed no lookup for a name that the worker asked for. OpenShell's documentation warns that a rule with a wildcard host opens that way.
- **The gateway log shows the start of each command.** Never put a secret in a command.
- **An early request can hang.** A request sent while OpenCode was still starting got no answer for 100 seconds. The probe waits until OpenCode says that it listens.
- **An extension could count requests.** A [middleware](https://docs.nvidia.com/openshell/latest/extensibility/supervisor-middleware) service may refuse a request before the secret is added. When the service is down, OpenShell blocks the traffic. Its interface still changes. We did not build one.

## How it is kept local

- **Package** — [openshell_amd64.deb](https://github.com/ai-openshell/packages/releases/download/v0.1.15/openshell_amd64.deb) v0.1.15, Apache-2.0. Its SHA-256 matches the one GitHub publishes: `fbb4cdb058e35a6026fd0277ced6c82fa48e805f949cf7ca3d305f2131341a90`. The trial [checks it](Support/OpenShell/Installation.cs) and unpacks it into `artifacts/`. Nothing is installed.
- **Images** — The supervisor is `quay.io/ai-openshell/supervisor@sha256:98c60b037187a12fbe8cb5a19cf005f5891e82d911b717c865fa50d01dd98460`. The [worker image](Worker/Dockerfile) is Debian, pinned by checksum, plus OpenCode.
- **Gateway** — Each probe starts its own gateway on loopback with its own folder, keys and empty home. `OPENSHELL_TELEMETRY_ENABLED=false` is set before it starts.
- **Policy** — The [worker](Support/OpenShell/GatewayFiles.cs) is user 1000, writes only to its workspace and `/tmp`, and may use two paths of the mock provider.

## Repeat it on Windows with WSL 2

OpenShell calls WSL 2 experimental, and we have not tried it. Prepare:

1. Ubuntu 24.04 in WSL 2, with the repository cloned inside it, not under `/mnt/c`.
2. **Docker Engine 28 or later inside that Ubuntu**, not Docker Desktop. The probes look for the sandbox's processes in `/proc` of that Ubuntu, where those of Docker Desktop should not appear.
3. The .NET 10 SDK, npm, Git and `openssh-client` inside Ubuntu.
4. A kernel with Landlock. This must print 3 or more:

```sh
python3 -c "import ctypes; print(ctypes.CDLL(None).syscall(444, None, 0, 1))"
```

Then run the command above. If a probe fails there, keep the result.

## Not tested

- A real model, a real provider and a real credential.
- WSL 2, macOS, Arm, Podman and the virtual machine driver.
- The public internet as a control. This computer reaches it only through a proxy, so the refusal of `example.com` proves less than the listeners on the host.
- A kernel without Landlock, and an attack on the sandbox itself. The probes try the ordinary ways out.
- A secret that the agent encodes before it writes it down. The screening finds the plain text only.
- Several sandboxes at the same time.
- IPv6, and other containers on the same host. The listener on the host uses IPv4 only.

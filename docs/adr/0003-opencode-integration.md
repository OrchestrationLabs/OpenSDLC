# What if OpenCode starts work and the connection drops?

**ADR 0003 · Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

**Record the attempt before sending it. Check what happened before trying again.**

## The problem

OpenCode receives the instruction to fix PAY-42. The connection drops before OpenSDLC receives a reply. The patch might already exist. Starting a new session immediately could apply the edit twice.

## How it would work

Evaluate one restricted OpenCode session per assignment attempt. Store a stable operation ID before sending the request. Save the returned session ID as soon as possible. The operation ID helps OpenSDLC track retries. It does not guarantee that OpenCode will ignore duplicate requests.

| Evidence after reconnecting | Next action |
| --- | --- |
| The request was never sent | Retry within the existing attempt budget. |
| A session is known | Inspect its status and workspace. Reconnect if supported, or collect the completed result. |
| The request may have arrived but the session cannot be identified | Pause. Show the operation ID, timing and available changes. Require someone to check the original attempt before authorizing a replacement. |

## What we give up

A command-line subprocess is easy to launch but harder to reconnect to. Direct calls to a model would make OpenSDLC responsible for session management and tool execution. With OpenCode, recovery depends on the exact runtime version. Some failures may need a person to resolve them.

## How to decide

Record [authentication and permitted use](../PROVIDER_ACCESS.md) first. Pin a version. Interrupt the client after acceptance, once before saving the session ID and once afterwards. Verify one edit on successful recovery, no replacement on uncertain recovery, cancellation and diff collection. Record any manual recovery steps.

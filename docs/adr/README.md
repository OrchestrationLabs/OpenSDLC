# Why OpenSDLC is designed this way

[Documentation guide](../README.md) · [Architecture](../ARCHITECTURE.md) · [Validation plan](../ROADMAP.md)

An architecture decision record (ADR) explains a choice, its cost and how to check it. **All six are proposed.** They describe what we plan to try. No experiment results are claimed.

For a concrete introduction, start with [what an agent can access](0006-workspace-isolation.md). For restart behaviour, read 0002 and 0003 together. One covers a workflow waiting for a person. The other covers an agent that may already be editing files.

| Question | Proposed answer |
| --- | --- |
| [0001 · Why start with one .NET application?](0001-modular-monolith.md) | Deploy one ASP.NET Core application and give each module a clear responsibility. |
| [0002 · How does a workflow wait through a restart?](0002-workflow-orchestration.md) | Try Elsa with PostgreSQL to remember where work paused. |
| [0003 · What if OpenCode starts work and the connection drops?](0003-opencode-integration.md) | Record the attempt before sending it. Check what happened before trying again. |
| [0004 · Can a team switch agent runtimes without rebuilding its board?](0004-provider-agnostic-agent-runtime.md) | Save what a stage requires and check what the chosen runtime can do. |
| [0005 · What exactly does a person approve?](0005-human-in-the-loop.md) | An approval covers one action on the evidence the reviewer saw. |
| [0006 · Where can an agent edit files and run tests?](0006-workspace-isolation.md) | Give each writer a disposable copy of the code and restrict what its processes can access. |

## Recording a decision

Review the proposed checks against the first working demo. Add the author, reviewer, tested versions, reproduction steps, evidence and outcome before marking a proposal accepted or rejected. If a later decision replaces an accepted one, link both records and mark the earlier one superseded.

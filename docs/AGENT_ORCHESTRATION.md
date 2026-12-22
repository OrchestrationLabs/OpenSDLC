# Coordinating agents within a stage

[Documentation guide](README.md) · [Column settings](WORKFLOW_CONFIGURATION.md) · [Architecture](ARCHITECTURE.md) · [Review policy](HUMAN_IN_THE_LOOP.md)

**Design proposal.** A solo agent is enough for the first release. Add a supervisor when the set of workers depends on what the task requires. Use fixed assignments when the work is predictable.

## Choosing an execution mode

| Mode | Configuration | Completion rule |
| --- | --- | --- |
| Single | One profile | Validate its required outputs. |
| Sequential | Ordered profiles with explicit bindings | Each step consumes accepted outputs from earlier steps. Stop on failure. |
| Parallel | Two or more independent assignments | Wait for every required result. Integrate and validate the combined output. |
| Conditional | Ordered predicates over typed inputs | Choose the first matching assignment. Pause if inputs are unknown or no fallback matches. |
| Supervisor | One coordinator and a separate allowlist of workers | Validate each proposed delegation. Join only dispatched assignments and check the final result. |
| Consensus | Independent reviewers of the same revision | Require the configured agreement threshold. Escalate ties, incomplete votes and unresolved blocking findings. |
| Check or manual | Zero agent profiles | Run a registered check or wait for a person to supply the required evidence. |

Consensus produces a recommendation. Only an authorized person can satisfy a mandatory human review.

## Example run

A duplicate notification needs a backend fix. The supervisor selects the backend worker and leaves the frontend worker idle. The join waits for one result. A UI change would require a separate assignment.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/diagrams/delegation.dark.png">
  <img alt="The supervisor proposes work, checks limits, evaluates integrated results and pauses when necessary." src="assets/diagrams/delegation.png">
</picture>

[Mermaid source](assets/diagrams/delegation.mmd)

## Delegation contract

The workflow runtime owns scheduling and recovery. The supervisor proposes a worker, objective, allowed scope, input references and expected outputs. The platform assigns identifiers and checks policy before invoking the runtime adapter. Workers cannot delegate further in this design.

| Record | Minimum content |
| --- | --- |
| Assignment | Run, stage, iteration, assignment ID, attempt, profile version, base revision, input hashes, deadline and reserved budget |
| Worker result | Assignment ID, attempt, terminal state, immutable output references, checks, usage and failure reason if applicable |
| Supervisor decision | Evaluated result IDs, proposed outcome, reason and requested revisions |

Persist accepted proposals before dispatch. Delivery retries reuse the same operation key. If a provider accepted work but the acknowledgement was lost, reconcile the session before scheduling more work. A late result from an earlier attempt remains visible in history and cannot satisfy the current join.

## Shared context and edits

Resolve the [profile and context budget](AGENT_PROFILES.md) before dispatch. The same rules apply to supervisors and workers.

- Pass versioned artifacts by reference. Each worker receives only the inputs it needs. Keep scratch memory private to the attempt. Cross-run reuse requires explicit selection and a fresh permission check.
- Send worker questions through recorded events. If a required answer is unavailable, pause the assignment. Free text cannot expand permissions.
- Give each writer a separate workspace based on the same revision. Integrate patches in stable assignment order in a fresh workspace. Stop on conflicts and preserve both patches for inspection.
- Test the combined tree even when each patch passed independently. A resolution creates a new revision and invalidates dependent checks and approvals.

## Budget and recovery tests

Count the first supervisor round as iteration one. Each revision consumes another iteration. Attempts count execution tries per assignment, including the first. Transport retries do not reset counters. The stage deadline covers every round. Apply the tightest applicable limits and charge supervisor usage too.

Reserve against the shared remaining budget before concurrent dispatch. With $10 left and two $6 requests, admit at most one. If the provider cannot bound or report usage, disable hard-cap execution for that adapter. Show unknown usage explicitly.

Test a skipped worker, duplicate completion, conflicting patches, cancellation during a join and a restart after dispatch. In every case verify the recorded assignment set, remaining allowance and number of edits.

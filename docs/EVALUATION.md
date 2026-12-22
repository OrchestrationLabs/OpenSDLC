# Evaluating an agent workflow

[Documentation guide](README.md) · [Product outcome](PRODUCT.md) · [Roadmap](ROADMAP.md) · [Review policy](HUMAN_IN_THE_LOOP.md)

**Phase 0 measures recovery.** The first release measures whether a developer can obtain a correct, reviewable diff. Model comparisons come later.

## A reproducible fixture

Deliver the same synthetic payment event twice. Before the fix, the regression test must reproduce two notifications. After the fix, the repeated event produces one notification and a distinct event still produces its own. Run independent checks against the collected diff in a clean workspace. Verify the original checkout remains unchanged.

| Experiment | Observation required |
| --- | --- |
| Uninterrupted run | Passing replay and distinct-event checks, reviewed diff and no remote publication |
| Restart during review | Same plan revision and evidence return after restart |
| Duplicate approval | One implementation dispatch and one resulting edit |
| Lost acknowledgement | Recover the original session or pause for reconciliation without a second edit |
| Superseded plan | Old approval cannot start implementation |
| Revoked connection | No silent provider switch, extra charge or new attempt |

A safe pause passes a recovery check but does not count as a completed fix. A fake proves the orchestration path only. Record live adapter results separately.

## Run record

Capture fixture version, base revision, workflow and profile revisions, runtime and model IDs, effective permissions, limits, start and end times, terminal state and evidence references. Include retries, human decisions, observed writes, test outcomes and provider-reported usage. Keep redacted evidence for failed and cancelled runs too.

| Metric | Definition |
| --- | --- |
| Accepted fixes | Reviewed diffs passing every required check divided by all started runs |
| First-pass success | Runs passing all checks before a revision divided by all started runs |
| Time to review | Start to first reviewable diff. Report human waiting time separately and count runs without a diff. |
| Interventions | Count mandatory approvals separately from corrections and recovery actions |
| Duplicate effects | Count unintended repeated writes or publications by operation ID. Any duplicate fails the recovery gate. |
| Cost per accepted fix | Sum reported spend across all attempts, including failures, divided by accepted fixes. Report unavailable if any cost is unknown or no fix was accepted. |

## Comparing agents later

Freeze the fixture, policy, environment and budget. Compare manual work, one agent and a supervised team on fresh workspaces. Change one factor per experiment. Use repeated trials and publish the number of attempts, failures, median duration and range. Review diff quality against the same criteria before comparing speed or spend. Keep projects and providers separate when usage units differ.

# Classify risk and route reviews

## Proposed defaults

Governance runs these rules outside the model. Agents may raise risk but cannot lower it. Pin an immutable policy version at run start. The operator configures project-relative globs, line thresholds and required checks. Normalize paths, include both sides of renames, and treat invalid or unbounded inputs as unknown. Count additions plus deletions across the diff. At plan time use declared paths and estimated size. At review use the actual patch and checks due for that stage.

| Rule | Classification | Who acts | On timeout |
| --- | --- | --- | --- |
| Only `docs/**`, up to 50 changed lines | Low | Continue if checks pass | None |
| Other known changes up to 200 lines, including docs over 50 | Medium | Continue if checks pass | None |
| Over 200 lines or protected paths such as `src/auth/**` and `**/migrations/**` | High | Local operator reviews | Stay paused |
| Critical paths such as `infra/production/**` | Critical | Local operator reviews if permitted | Stay paused |
| Missing inputs, unreadable binary size or missing required result | Unknown | Operator supplies evidence and reruns classification | Stay paused |
| Forbidden path such as `secrets/**` or denied tool | Denied | Block before side effects | Never override |

- Store each ladder entry as level, action, required role and timeout outcome. Persist matched rules, paths, counts, check results, evidence hashes and evaluation time. Use case-normalized repository paths and glob segments where `**` matches zero or more directories.
- Deny wins. Failed checks block progression until fixed. Unknown pauses even if another rule is known. Otherwise use the highest matching level across plan, actual diff, agent raises and stricter current restrictions. A lower plan estimate cannot lower the final decision.
- Check before dispatch and again before integration. Apply the stricter of mandatory gates and the column threshold. Even low risk cannot bypass required plan approval. A changed diff invalidates its old approval.
- In v0.1 escalation means pause and notify the [local operator](../../../docs/adr/0012-local-operator.md) in the review inbox. Show reasons and the next permitted action. No external paging or timeout approval.

[Risk ADR](../../../docs/adr/0011-risk-classification.md)

Use the pinned [check and artifact contract](../define-checks-and-artifacts/design.md) for all evidence.

# Reuse valid stage results

## Proposed rules

- Compare the actual inputs used by each stage. Include relevant requirements, acceptance criteria, base commit, effective agent instructions, configuration and input artifact hashes. Keep existing runs on their saved versions. Reuse applies to successful results in the same run, never to an approval for another revision.
- Ignore position, unrelated comments and titles unless actually consumed as inputs. Treat missing provenance as unknown. Recheck current policy even for a matching result.
- Keep old results visible. Block dependent work during a revision. Mark affected results outdated when their inputs change and revoke approvals tied to superseded evidence. Reject late completions for an older revision.
- For example, changing the patch invalidates tests, security checks and the review that depends on them. Research and the unchanged plan remain valid. A replacement needs its own approval where required.
- Check scope, access and the pinned run before reading cached evidence. Reject missing artifacts or mismatched hashes. Preserve provenance for each stage run and attempt.
- Walk consumed artifact links transitively. Stop at unaffected branches. Rerun a stale stage only on an authorized workflow transition or explicit command.

[Approval scope](../../../docs/adr/0005-human-in-the-loop.md) · [Execution commands](../project-board-from-runs/design.md)

Use the pinned [check and artifact contract](../define-checks-and-artifacts/design.md) for all evidence.

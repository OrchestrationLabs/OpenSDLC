# Pin checks and evidence

**ADR 0013 · Proposed** · [All ADRs](README.md) · [Contract](../../openspec/changes/define-checks-and-artifacts/design.md)

- **Decision** — Pin check definitions and bind plans, diffs and reports to an exact base and content hash.
- **Why** — Free text cannot establish which patch passed. General agent handoffs can wait until v0.2.
- **Check** — Change one byte or check version and reject the previous report. Block missing and timed-out results.

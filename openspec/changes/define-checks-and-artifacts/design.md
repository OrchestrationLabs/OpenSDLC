# Define checks and artifacts

## Check

- Pin ID, version, executable, argument list, relative working directory, required flag, positive timeout in seconds and expected exit code. Validate against project policy before publishing. Never execute commands supplied in agent output.
- Example — Run `dotnet test --no-restore` at the sandbox root on the exact patched base. Require exit 0 within 120 seconds. Restrict children and deny network and credentials.
- On timeout kill the process tree. Failed, missing, cancelled or timed-out required checks block advancement. Recheck after a patch or definition change.

## Immutable evidence

Each artifact has an ID, kind, schema version, revision, run, stage run, attempt, producer, base commit, parent hashes and SHA-256 of exact stored payload bytes. Verify hashes before reuse. Reject unsafe patch content instead of editing the bytes.

| Kind | Required payload |
| --- | --- |
| Plan | Proposed steps, declared paths, estimated additions and deletions, acceptance criteria and required check versions |
| Diff | Plan hash, patch file, paths including both sides of renames, actual additions and deletions |
| Test report | Diff hash, check ID and version, duration, outcome, nullable exit code and redacted log reference |

[ADR 0013](../../../docs/adr/0013-checks-and-artifacts.md) · [Risk](../classify-risk/design.md) · [Reuse](../reuse-stage-results/design.md)

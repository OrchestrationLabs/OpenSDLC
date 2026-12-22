# OpenCode connections and provider access

[Documentation guide](README.md) · [Runtime decision](adr/0003-opencode-integration.md) · [Profiles](AGENT_PROFILES.md) · [Roadmap](ROADMAP.md)

**Phase 0 investigation.** OpenCode runs the coding session. The selected model provider controls account access and billing. A successful interactive login alone leaves permission for unattended or shared use unresolved.

## Connection choices

| Connection | Initial status | Evidence needed |
| --- | --- | --- |
| Local fake | Default for tests | Deterministic results without credentials or network access |
| OpenCode with provider API access | Candidate for a controlled experiment | Verified account scope, spending authorization, supported authentication and a restricted test session |
| OpenCode with subscription or OAuth login | Unverified per provider and plan | Documented support for the exact client, execution mode and account arrangement |
| Shared connection for multiple operators | Outside v0.1 | Separate review of permitted use, identity, isolation and billing ownership |

A subscription is a billing arrangement. OAuth is an authentication mechanism. Record them separately. An interactive sign-in may still incur usage charges. Never switch to a paid API key automatically.

## Phase 0 experiment

1. Pin the OpenCode version and select a synthetic repository. Record the provider, plan, model, execution mode and whether the operator is present. Consult the [provider configuration guide](https://opencode.ai/docs/providers/), the [server API](https://opencode.ai/docs/build/api) and the provider's own current terms. Save dated links and the scope they cover.
2. Use a dedicated test identity through a supported flow. Store only an opaque connection reference in OpenSDLC. Keep credentials outside Git, prompts, artifacts, traces and worker-readable paths. Verify that the agent cannot read the credential store. If this boundary cannot be enforced, stop the live test.
3. Exercise connection validation, session creation, cancellation and reconnection within the authorized budget. If the client disconnects after dispatch, reconcile the original operation before considering another attempt.
4. Simulate expiry, revoked access, quota exhaustion and missing usage data with a fake. Pause with a specific remedy. Reauthorization must preserve the operation identity. Record unknown cost as unknown.
5. Record a decision for each tested combination. Leave ambiguous cases disabled. Keep the fake available even when no live connection qualifies.

## Decision record template

| Field | Record |
| --- | --- |
| Runtime and account | Version, provider, plan, model and identity type |
| Access | Authentication method, billing arrangement and approved usage scope |
| Evidence | Documentation links, review date, reviewer and redacted test results |
| Failure behaviour | Expiry, revocation, ambiguous dispatch and quota handling |
| Decision | Supported for the stated scope, blocked, or unresolved |
| Recheck | Runtime, plan, provider policy or deployment mode changes |

Never include credentials or session tokens in the record. Approval of a code change does not authorize spending or sharing an account.

# Authenticate the local operator

- [ ] 1.1 Implement session creation, origin checks, CSRF protection and revocation.
- [ ] 1.2 Require the session on every run and project endpoint. Limit the open event streams per run and in total. Let the operator remove a finished run, so that a full store recovers without a restart.
- [ ] 1.3 Run the [session scenarios](specs/operator-session/spec.md) and record results in [ADR 0012](../../../docs/adr/0012-local-operator.md).

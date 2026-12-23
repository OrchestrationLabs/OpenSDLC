# Authenticate the local operator

- Bind to loopback. Exchange a per-install secret for a revocable HttpOnly SameSite session. Keep secrets out of URLs and logs.
- Validate the expected origin and CSRF token on writes. Check project access on reads and deliveries. Audit decisions by operator ID.
- Logout invalidates the session and outstanding action tokens. Close both streams. Preserve pending reviews for a fresh login. Never share operator credentials with workers.

[ADR 0012](../../../docs/adr/0012-local-operator.md) · [Local stack](../bootstrap-local-stack/proposal.md)

# Authenticate the local operator

- [x] 1.1 Implement session creation, origin checks, CSRF protection and revocation.
- [x] 1.2 Require the session on every run and project endpoint. Limit the open event streams per run and in total. Let the operator remove a finished run, so that a full store recovers without a restart.
- [ ] 1.3 Run the [session scenarios](specs/operator-session/spec.md) and record results in [ADR 0012](../../../docs/adr/0012-local-operator.md).
- [ ] 1.4 Add one browser test through the Vite proxy: sign in, start a run, let the session expire and sign out. Confirm the license and the maintainer of the browser tool first.
- [x] 1.5 Let a second open tab take over the token of a new session, so that it needs no reload and keeps its unsent text.
- [x] 1.6 Let a command print a [one-time sign-in link](design.md#one-time-link), so that nobody has to open the secret file. Show that command on the sign-in page with a copy button. Test a used, an expired and a wrong code, and a restart. Verify that the code appears in no log or trace.

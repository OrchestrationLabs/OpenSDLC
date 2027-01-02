# Authenticate the local operator

- Bind to loopback. Exchange a per-install secret for a revocable HttpOnly SameSite session. Keep secrets out of URLs and logs.
- Validate the expected origin and CSRF token on writes. Check project access on reads and deliveries. Audit decisions by operator ID.
- Logout invalidates the session and outstanding action tokens. Close both streams. Preserve pending reviews for a fresh login. Never share operator credentials with workers.
- Sign-in belongs to the host. It uses the cookie authentication, antiforgery, authorization and rate limiting of ASP.NET Core. The store of open sessions is in memory, so a restart signs the operator out.
- On Linux and macOS the API refuses to start when other users may open the secret file. On Windows it relies on the folder, which is the user folder by default.
- Every endpoint needs a session unless it says otherwise. Only health and sign-in do. A test checks every mapped endpoint.
- Sign-in itself checks the origin and takes no CSRF token, because no session exists yet. Another site would also need the secret. Five attempts a minute are allowed, right or wrong.
- A session lasts 12 hours and is not extended. An open stream keeps no session alive and closes when its session ends.
- A tab that signs in or out tells the other tabs only that. Each one asks the API for the session and its token, and keeps its unsent text. No token is stored or sent between tabs.
- A decision carries the fixed operator ID `local-operator`. There is no user record behind it.

## One-time link

- The operator runs a command. It reads the secret file, asks the running API for a code and prints a link. Pasting the secret keeps working.
- The sign-in page shows the command with a **Copy** button. It cannot create the link itself: before sign-in, any other program on the computer could ask for one too. The command proves who asks, because it can read the secret file.
- The link carries a random code, never the secret. The code works once, for two minutes, and is kept in memory only. A new code replaces the one before, so at most one is open.
- Put the code after the `#` of the address, because a browser does not send that part to a server. The page removes it from the address and exchanges it for a session with a normal sign-in request. Origin check and attempt limit stay the same.

[ADR 0012](../../../docs/adr/0012-local-operator.md) · [Local stack](../bootstrap-local-stack/proposal.md)

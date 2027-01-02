# The image of the sandboxed worker: Debian with Git, curl and Python, plus the pinned OpenCode.
FROM buildpack-deps:trixie-scm@sha256:89616a31658cb4824ce7265ae639c9240d91662ac28a88538e644b5ae277e02f
COPY opencode /usr/local/bin/opencode
RUN mkdir --parents --mode=1777 /sandbox/work

# Give feedback from the card

- [x] 1.1 Phase 0 — Build the primary stage thread against the [fake agent](../../specs/offline-agent/spec.md). Render questions, answers and inline evidence. Keep approval separate.
- [x] 1.2 Phase 0 — Stream whole fake messages over SSE. Test reconnect, duplicate delivery and filters. Selecting an earlier stage moves to the [two-column demo](../review-local-change/tasks.md), where the second stage arrives.
- [ ] 1.3 v0.1 — Add authorized board summaries. Test redaction across chunks, delayed replies, pause, abort and queued instructions against the [capability matrix](../../../docs/adr/0004-provider-agnostic-agent-runtime.md).
- [ ] 1.4 v0.1 — Check the shape of every API reply and stream event at run time, and show an unreadable one as an error. Wait longer after each failed reconnect, up to a limit. Send a heartbeat on a quiet stream, so that a dead connection is noticed.
- [ ] 1.5 Run [conversation scenarios](specs/card-conversation/spec.md) with the fake and record verified live capabilities separately.

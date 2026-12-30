# Give feedback from the card

- [x] 1.1 Phase 0 — Build the primary stage thread against the [fake agent](../../specs/offline-agent/spec.md). Render questions, answers and inline evidence. Keep approval separate.
- [x] 1.2 Phase 0 — Stream whole fake messages over SSE. Test reconnect, duplicate delivery and filters. The [two-column demo](../review-local-change/tasks.md) lets the operator select an earlier stage.
- [ ] 1.3 v0.1 — Add authorized board summaries. Test redaction across chunks, delayed replies, pause, abort and queued instructions against the [capability matrix](../../../docs/adr/0004-provider-agnostic-agent-runtime.md).
- [ ] 1.4 v0.1 — Check the shape of every API reply and stream event at run time, and show an unreadable one as an error. Wait longer after each failed reconnect, up to a limit. Send a heartbeat on a quiet stream, so that a dead connection is noticed.
- [ ] 1.5 v0.1 — Show [one conversation per card](design.md#proposed--one-conversation-per-card) in place of one per stage, with the [recipient](design.md#who-receives-a-message) above the text field. Test a rerun, a filter during a new message, a draft whose recipient ends, and 1,000 entries. Use it with the keyboard, a screen reader and at 375 pixels.
- [ ] 1.6 Run [conversation scenarios](specs/card-conversation/spec.md) with the fake and record verified live capabilities separately.

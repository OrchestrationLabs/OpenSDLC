# Run a fake agent offline

Start after the [API boundary](../../bootstrap-local-stack/tasks.md#api) exists.

- [x] 1.1 Define the minimal assignment and result types at the adapter boundary.
- [x] 1.2 Emit a plan and question, consume one valid answer and revise the plan. Simulate a patch only after explicit approval. Test cancellation without provider access.
- [x] 1.3 Run the [scenarios](specs/offline-agent/spec.md) locally. Document [one reproducible command](../../../../src/backend/README.md#offline-agent) for the [CI check](../../bootstrap-local-stack/tasks.md#ci).

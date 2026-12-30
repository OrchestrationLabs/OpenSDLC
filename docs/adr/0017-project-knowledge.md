# Keep project knowledge small and accepted by a person

**ADR 0017 · Proposed** · [All ADRs](README.md) · [Architecture](../ARCHITECTURE.md) · [Evidence plan](../../openspec/changes/add-project-knowledge/tasks.md)

- **Decision** — Store short entries in the Projects module. A person writes or accepts each one. Fixed rules choose what a run receives, and every attempt records it. Agents only suggest. Add no memory service, embedding or automatic capture of conversations.
- **Why** — Agents repeat mistakes when each run starts from zero. A memory that agents write themselves can keep an instruction that a stranger planted, and [one study](https://arxiv.org/abs/2606.04329) found that agents which write memory more freely are easier to attack this way. Large context files raised [cost without a clear gain](https://arxiv.org/html/2602.11988). OpenViking was considered in December 2026. It needs another server and models, its server is AGPL-3.0, and its agent plugins capture every turn. It may return as a read-only source.
- **Check** — Plant a rule through an imported issue and verify that no run receives it. Withdraw an entry and list every run that had it. Compare corrections, accepted fixes and cost with and without entries, and drop the feature if nothing improves.

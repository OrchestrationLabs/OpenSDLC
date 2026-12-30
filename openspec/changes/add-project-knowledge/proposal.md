# Remember what a project has learned

**Proposed · v0.2** · [Design](design.md) · [Scenarios](specs/project-knowledge/spec.md) · [Decision](../../../docs/adr/0017-project-knowledge.md) · [Tasks](tasks.md)

## Why

Every run starts from zero. An agent cannot see a decision that was made in a meeting, and it repeats a mistake that a person corrected last week.

## What Changes

- Keep short entries that a person accepted: conventions, decisions, terms, owners and lessons.
- Apply company-wide entries to every project. A project adds its own.
- Say which kind of agent an entry is for.
- Download the entries as one file.
- Give a run only the entries that fit it, and record which ones it received.
- Let an agent suggest an entry. A person accepts, changes or rejects it.

## Capabilities

### New Capabilities

- `project-knowledge` — Keep, choose and correct what agents should know.

## Impact

[Product](../../../docs/PRODUCT.md#project-knowledge) · [Agent access](../../../docs/INTEGRATIONS.md#agent-access-and-memory) · [Settings](../add-settings/design.md) · [Roadmap](../../../docs/ROADMAP.md#later-milestones)

# Trigger a deployment for low-risk changes

**Proposed · v0.4** · [Design](design.md) · [Scenarios](specs/deployment-trigger/spec.md) · [Decision](../../../docs/adr/0016-deployment-trigger.md) · [Tasks](tasks.md)

## Why

A small, checked change should not wait for someone to press a button in another tool. A risky one should always wait.

## What Changes

Let OpenSDLC start the team's own pipeline for a merged change. Per environment the operator chooses Off, Ask or Automatic for low risk. OpenSDLC triggers and watches. The pipeline deploys.

## Capabilities

### New Capabilities

- `deployment-trigger` — Start and follow an existing pipeline.

## Impact

[Settings](../add-settings/design.md) · [Risk rules](../classify-risk/design.md) · [GitHub](../../../docs/INTEGRATIONS.md#github) · [Roadmap](../../../docs/ROADMAP.md#later-milestones)

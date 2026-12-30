# Let users adjust how much runs by itself

**Proposed · v0.2** · [Design](design.md) · [Scenarios](specs/automation-settings/spec.md) · [Tasks](tasks.md)

## Why

One team wants to approve every step. Another wants routine work to finish overnight. Both need the same product with different switches, and safe defaults until they choose.

## What Changes

Add one settings page for each project and board. It shows what runs by itself, up to which limit, and who changed it last.

## Capabilities

### New Capabilities

- `automation-settings` — Adjust automation within fixed safety rules.

## Impact

[Product](../../../docs/PRODUCT.md#settings) · [Automatic pull](../pull-ready-work/proposal.md) · [Deployments](../trigger-deployments/proposal.md) · [Risk rules](../classify-risk/design.md)

# ADR 0005 · Bind human approval to the reviewed evidence

**Proposed** · [All decisions](README.md) · [Architecture](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md)

## Context

A safe plan can produce a sensitive change. Approval of a plan cannot establish that the resulting diff is safe to publish.

## Proposal

Evaluate policy before each consequential action. Bind a decision to the action, reviewer, revision and evidence. Allow low-risk work after required checks, pause on uncertainty and keep prohibited actions blocked. Require plan review in the first demo.

## Alternatives

Reviewing every transition interrupts routine work. Letting the agent decide its own permissions makes the result depend on untrusted input.

## Consequences

Reviewers may need to approve again after a revision. Show what changed and why the previous decision no longer applies.

## How to validate

Approve revision A, replace it with B and replay the old decision. Expect no continuation for B. Check a routine documentation change, an unknown risk and a forbidden publish request separately.

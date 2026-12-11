# ADR 0001: Record architecture decisions

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Orah is a long-term project that will likely change hands with contributors. Code shows *what* was built, but not *why*. Without the why, future us (or a contributor) will undo good decisions or repeat old debates.

## Decision

Every significant decision gets a short Architecture Decision Record (ADR) in `docs/adr/`, numbered in order: `NNNN-short-title.md`.

Each ADR has: Status, Date, Context, Decision, Consequences, and Alternatives considered.

An ADR is never edited to change its decision. If we change our mind, we write a new ADR that **supersedes** the old one and mark the old one `Superseded by ADR NNNN`.

## Consequences

- Good: the reasoning behind Orah is always visible, which helps contributors, interviews and our own memory.
- Cost: a few minutes of writing per decision.

## Template

```markdown
# ADR NNNN: Title

- **Status:** Proposed | Accepted | Superseded by ADR NNNN
- **Date:** YYYY-MM-DD

## Context
## Decision
## Consequences
## Alternatives considered
```

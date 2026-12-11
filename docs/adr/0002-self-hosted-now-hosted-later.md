# ADR 0002: Self-hosted now, hosted version later (open core)

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Orah could be (A) self-hosted only, where every person runs their own copy, or (B) self-hosted now plus a hosted service later for non-technical people. B could become a business, but supporting many users is very expensive to retrofit if the system wasn't designed for it.

## Decision

**Option B.** Orah is open source and self-hostable from the start. A hosted version may follow later. We don't build the hosted service yet, but we design for it now:

- Every piece of stored data is owned by a user (a `user_id` on everything), even while there's only one user.
- Authentication goes through an adapter: simple local auth for self-hosted, a full identity provider for hosted.
- Each user's third-party tokens (Google, Spotify) are encrypted separately.
- One codebase, two deployment modes (`self-hosted` and `hosted`), chosen by configuration.

## Consequences

- Good: a path to everyday users and a possible business, without a rewrite.
- Good: forces clean data ownership, which is good security practice anyway.
- Cost: a bit more design work up front (user scoping, auth adapter).
- Deferred: billing, scaling, and privacy compliance for hosting other people's data (Canada's PIPEDA, the EU's GDPR).
- Follow-up: the license choice (step 8) must account for this model. MIT or Apache let anyone host Orah commercially; AGPL requires hosted forks to share their changes.

## Alternatives considered

- **Self-hosted only:** simpler, but limits Orah to technical users and closes the door on a hosted product.

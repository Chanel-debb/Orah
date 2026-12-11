# ADR 0008: One repository for everything

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Orah has a backend (C# / .NET), apps (React Native + Expo), docs and specs. They change together: a new feature usually touches the API, the app and a spec at once.

## Decision

Keep everything in **one repository** (a monorepo): `docs/`, `specs/`, the backend under `src/`, and the app under `apps/`. Exact layout is decided with the code structure in step 4.

## Consequences

- Good: one pull request can change the brain, the app and the spec together, so they never drift apart.
- Good: one place for contributors to find everything, one issue tracker, one history.
- Good: Spec Kit and Claude Code see the whole project.
- Cost: CI must be smart enough to only build and test the parts that changed.
- Cost: two toolchains (.NET and Node) in one repo.

## Alternatives considered

- **Separate repos for backend and app:** cleaner toolchains, but changes that span both get split across pull requests and versions drift.

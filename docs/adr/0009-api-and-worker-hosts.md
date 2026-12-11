# ADR 0009: API and Worker as two hosts from one codebase

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Some of Deb's work happens when you talk to her (chat, voice notes). Other work must happen on time even when nobody is chatting: hype notifications, routines, saving memories, and later check-ins. If that background work lives inside the API process, an API restart or overload can make a hype notification or check-in late or lost.

## Decision

The brain runs as **two hosts built from the same codebase and modules**:

- **API host** (ASP.NET Core): serves the app over HTTPS and SignalR.
- **Worker host** (.NET background service): runs scheduled and background jobs.

Both use the same core modules and the same database. Jobs are stored in PostgreSQL so they survive restarts. The specific job scheduling library is chosen during the code structure work.

## Consequences

- Good: hype notifications and check-ins keep working even if the API restarts.
- Good: each host can be scaled separately later.
- Good: still a modular monolith (ADR 0007), not microservices.
- Cost: two processes to deploy and monitor instead of one.

## Alternatives considered

- **Background jobs inside the API:** simpler to start, but ties time-critical work to the API's health. Rejected because check-ins must be reliable.

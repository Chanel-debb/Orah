# ADR 0018: Scheduling with Quartz.NET, background work with Wolverine

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

The Worker ([ADR 0009](0009-api-and-worker-hosts.md)) has two different kinds of jobs:

1. **"When" problems:** hype moments at exactly the right time, routines, **safety check-ins that must never be silently missed**, calendar sync, nightly chat summaries, and emptying the trash after 15 days.
2. **"Don't lose this" problems:** saving memories after each exchange, generating Deb's voice clips, sending push notifications.

The choice is judged **for the long run**: thousands of users on the hosted version, several Workers running at once, safety-critical check-ins, and licenses that won't box in an open source project. This matters more than usual: in 2025 and 2026 several popular .NET libraries moved to commercial licenses (MassTransit v9, MediatR, AutoMapper).

## Decision

### Quartz.NET is the clock
- Handles all time-based work: hype moments, routines, check-ins, calendar sync, nightly summaries, trash cleanup.
- **Clustered on PostgreSQL**, so several Workers can run safely without double-firing.
- **Misfire handling:** if the server is down when a check-in is due, Quartz fires it as soon as it's back, instead of silently skipping it.
- Built-in dashboard (locked down, admin only) and OpenTelemetry support.
- License: **Apache 2.0**. Very active (version 4.x, about 200 million downloads at the time of writing).

### Wolverine is the reliable delivery system
- Handles background work: memory saving, voice clips, push sending.
- **Transactional outbox:** a job is saved in the same database transaction as the change that caused it, so a crash can never lose it.
- **Durable scheduled messages**, persisted in PostgreSQL and recovered after restarts.
- Runs on **PostgreSQL only** for self-hosters, and can switch to **Amazon SQS** for the hosted version without changing application code.
- License: **MIT**. Very active.

### Our own tables stay the source of truth
- `SCHEDULED_HYPES`, `ROUTINES` and similar tables hold what's coming, so users can see and cancel it ("trust first"). The scheduler and queue execute; they don't own the data.
- Moving "Gym" from 5:30 to 6:00 updates our row, then reschedules the trigger.

### Behind ports
- Core defines interfaces for scheduling and background work ([ADR 0007](0007-ports-and-adapters.md)). Quartz.NET and Wolverine live in adapter projects and can be replaced.

## Consequences

- Good: safety-critical timing with misfire recovery and clustering from day one.
- Good: no lost background work, thanks to the outbox.
- Good: permissive licenses (Apache 2.0, MIT), large and active communities.
- Good: only PostgreSQL needed for self-hosting; SQS available at scale.
- Cost: two libraries to learn instead of one.
- Cost: Quartz.NET's API is more verbose than some alternatives.

## Alternatives considered

- **Hangfire:** popular, with a nice dashboard and retries, but the core is LGPL, advanced features are proprietary (Hangfire Pro), and PostgreSQL support is a community package rather than official. Rejected for long-run risk.
- **TickerQ:** modern and pleasant to use, but its licensing appears to be changing (paid plans, and a 2026 fork of the earlier MIT/Apache version). Rejected for license instability.
- **MassTransit:** v9 is commercial. Rejected.
- **AWS EventBridge Scheduler + SQS only:** massive scale and fully managed, but ties Orah to AWS and doesn't work for self-hosters. Could sit behind the same ports later for the hosted version.
- **Our own polling loop:** simple and educational, but we'd rebuild retries, clustering and misfire handling ourselves.

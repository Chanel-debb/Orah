# ADR 0006: Host on AWS

- **Status:** Accepted (specific AWS services to be decided during architecture)
- **Date:** 2026-12-10

## Context

Orah's brain must be always on, because hype notifications and check-ins have to fire on time even when your phone is asleep. Deborah is also working toward the AWS Solutions Architect Associate certification.

## Decision

Deborah's own Orah, and the future hosted version, run on **AWS**. Self-hosters can run Orah anywhere that runs containers.

Starting point (to be refined in the architecture step): containerized backend, managed PostgreSQL, a secrets vault for keys and tokens, and managed monitoring.

## Consequences

- Good: real hands-on AWS experience that lines up with the certification.
- Good: managed services for the database, secrets and monitoring reduce operations work.
- Cost: AWS can get expensive if left unmanaged, so we need budget alerts from day one.
- Rule: nothing in the core may depend on AWS-specific APIs directly. Cloud services sit behind adapters so self-hosters aren't locked in.

## Alternatives considered

- **Azure:** natural fit with .NET, but AWS lines up with the certification goal.
- **A simple VPS (for example Hetzner or DigitalOcean):** cheaper and simpler, and still a valid self-hosting target, but less career value.

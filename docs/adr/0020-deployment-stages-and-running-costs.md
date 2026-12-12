# ADR 0020: Deployment stages and running costs

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

[ADR 0006](0006-hosting-aws.md) chose AWS and left the specific services open. Deb has to be always on, because hype notifications must fire on time even when your phone is asleep.

The long-run shape is clear: containers plus managed PostgreSQL. What changes the bill most is *where* the containers run. A load balancer and a container cluster make sense for thousands of users, but for one user they are mostly paying for capacity nobody uses. Deborah is willing to invest in running costs, and a budget alert is already set up on the AWS account.

## Decision

**Same containers at every stage. Only where they run changes.**

| Stage | When | Setup | AWS per month |
|-------|------|-------|---------------|
| **0: Build** | Now, until "Deb says hi" works end to end | Docker Compose on Deborah's laptop (API, Worker, PostgreSQL, voice service if needed) | about $0 |
| **1: Personal** | Around v0.1, when Deb needs to run 24/7 | One Graviton EC2 server (t4g.small) running Docker Compose (API, Worker, Caddy for HTTPS, optional voice service), plus RDS PostgreSQL (db.t4g.micro) | about $37 to $40 |
| **2: Hosted** | When other people use the hosted version | ECS on Fargate (ARM), Application Load Balancer, RDS (Multi-AZ once people depend on it) | about $77 and up, before scaling |

### Rules

- **Containers from day one.** The same images run on the laptop, on EC2 and on Fargate. Moving between stages is a deployment change, never a code change.
- **Stage 1 is the self-hosting path.** The Docker Compose setup Deborah runs is the same one self-hosters will use on any server ([ADR 0002](0002-self-hosted-now-hosted-later.md)). We use our own self-hosting experience every day, so it stays good.
- **Managed PostgreSQL from stage 1.** Memories are the most precious data in Orah. RDS gives automated backups, point-in-time restore and patching. Running PostgreSQL on the same server (about $15 a month cheaper) stays a documented option for self-hosters, not for us.
- **Graviton (ARM) everywhere.** Cheaper than Intel for the same work. .NET 10 and Python both run on ARM64, and we build multi-architecture images so self-hosters on Intel are covered too.
- **No NAT Gateway in stage 1.** One costs at least $32 a month before it moves a single byte. For stage 2, decide at that time between public-subnet tasks with locked-down security groups, IPv6 outbound, or a NAT Gateway once the hosted version can pay for it.
- **Keep public IPv4 addresses to a minimum.** Every one costs about $3.65 a month, in use or idle.
- **Secrets:** SSM Parameter Store (SecureString, free standard tier) for config and API keys; one KMS key for app-level token encryption; Secrets Manager only where AWS manages rotation for us (the RDS password).
- **Region:** US West (Oregon), `us-west-2`, for stage 1. It's close to Vancouver and among the cheapest regions. Revisit for the hosted version (for example Canada Central if Canadian data residency matters to users).
- **Budget alerts stay on**, with a threshold at each stage's expected total.

## Running costs (checked December 2026, on-demand prices)

### Stage 1, AWS

| Item | Per month |
|------|-----------|
| EC2 t4g.small ($0.0168 an hour) | about $12.26 |
| RDS PostgreSQL db.t4g.micro | about $11.68 |
| Database storage (20 GB) | about $2.30 |
| Server disk (20 GB gp3) | about $1.60 |
| One public IPv4 address | $3.65 |
| Route 53 hosted zone + domain | about $1.83 (a .com) to $3.67 (a .co) |
| KMS key + one Secrets Manager secret | $1.40 |
| Logs, backups beyond the free amount, data transfer | a few dollars |
| **Total** | **about $37 to $40** |

If an open-source voice wins the listening test ([ADR 0016](0016-voice-services.md)), the voice service may need a bigger server (t4g.medium, about $12 more a month). That is still cheaper than paying per character for a commercial voice.

### Everything once Deb runs 24/7 (stage 1)

| Item | Per month |
|------|-----------|
| AWS hosting (above) | about $37 to $40 |
| Deb's brain: Opus chat + Haiku background ([ADR 0015](0015-ai-models.md)) | $11 to $31 |
| Hearing you: Deepgram ([ADR 0016](0016-voice-services.md)) | about $1 |
| Deb's voice ([ADR 0016](0016-voice-services.md)) | $6 to $25 (less with an open-source voice) |
| Web search: Brave free credits ([ADR 0019](0019-web-search.md)) | $0 |
| **Total** | **about $57 to $96, roughly $70 typical** |

Plus app store fees: Apple Developer Program $99 a year, Google Play $25 one time.

### Helpful facts

- During stage 0, the only real cost is a few dollars of AI testing.
- The AWS account's $200 in credits covers about 5 months of stage 1 hosting. Credits only cover AWS, not Anthropic, Deepgram or the voice service.

### Ways to bring it down if needed

| Lever | Saves per month |
|-------|-----------------|
| Sonnet instead of Opus for chat | about $5 to $15 |
| An open-source voice | up to about $25 |
| One-year reserved database (after usage is stable) | about $4 |
| Savings plan for the server (after usage is stable) | a few dollars |
| Stop anything not in use during development | varies |

## Consequences

- Good: Deb is always on for about the cost of a phone plan, with real backups.
- Good: no rewrite between stages, and the self-hosting path gets tested every day.
- Good: stage 1 teaches EC2, VPC, security groups, IAM and RDS; stage 2 adds ECS, load balancing and scaling. Both line up with the AWS certification.
- Cost: stage 1 is a single server, so a server problem means Deb is down until it restarts. Fine for one user; stage 2 removes that.
- Follow-up: write the deployment runbook (Docker Compose file, server setup, backups and restore test) before stage 1.
- Follow-up: revisit this ADR when moving to stage 2, or if the monthly bill goes over budget.

## Alternatives considered

- **ECS on Fargate with a load balancer from day one:** about $77 a month for one user, mostly fixed costs (the load balancer alone is about $16 plus its IP addresses). Kept as stage 2.
- **Kubernetes (EKS):** the control plane alone is about $73 a month, and Orah is one modular monolith. Overkill for now.
- **PostgreSQL on the same server:** about $15 a month cheaper, but backups, restores and patching become our job. Fine for self-hosters, not for Deborah's own data.
- **Running only on the laptop:** free, but not always on, so hype notifications would miss.

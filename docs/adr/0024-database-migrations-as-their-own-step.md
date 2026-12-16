# ADR 0024: Database migrations run as their own step

- **Status:** Accepted
- **Date:** 2026-12-15

## Context

Every change to the database (a new table, a new column, an index) is an EF Core migration, reviewed in a pull request like code ([engineering standards §9](../04-engineering-standards.md#9-database-changes)). Something has to apply those migrations to each database: on a contributor's laptop, in tests, and later on EC2 and Fargate ([ADR 0020](0020-deployment-stages-and-running-costs.md)).

The simplest way is to have the API apply them when it starts. But Orah has two programs that share one database, the API and the Worker ([ADR 0009](0009-api-and-worker-hosts.md)), and later several copies of each. If each one migrates on startup, they race each other to change the schema. It also means the API needs permission to change the schema, which is more than it should ever have once row-level security protects each user's data.

This decision sets how every schema change reaches every deployment stage for years, so it gets an ADR. The research is in [specs/001-project-skeleton/research.md](../../specs/001-project-skeleton/research.md#r6-how-migrations-run-adr-needed) (R6).

## Decision

**Migrations run as a separate, one-time step, before the API and Worker start. The API and Worker never migrate the database themselves.**

- The step is an **EF Core migration bundle**: a small program built by `dotnet ef migrations bundle` from `Orah.Infrastructure`. It applies any pending migrations and exits.
- **Locally,** Docker Compose runs it as a `migrate` service. The API and Worker start only after it finishes successfully.
- **In tests,** the integration tests apply the same migrations to their own PostgreSQL container.
- **In every later stage** (EC2, then Fargate), the same bundle runs once per deployment, before the new API and Worker start. Same containers at every stage, as ADR 0020 says.
- **The API and Worker connect with a database user that can read and write data but can't change the schema.** That user is introduced with the first table and row-level security in milestone 1. Only the migration step uses the user that owns the schema.

## Consequences

- Good: **no races.** Only one thing ever changes the schema, however many copies of the API and Worker are running.
- Good: **least privilege.** The API can't alter or drop tables, which limits the damage if it's ever compromised, and fits row-level security.
- Good: **one path everywhere.** The laptop, CI, EC2 and Fargate all migrate the same way, so stage 1 holds no surprises.
- Good: **a failed migration stops the deployment** before new code runs against an old schema.
- Cost: **one more moving part.** Compose and each deployment have an extra step to keep in order.
- Cost: **migrations must stay compatible with the running version** of the API during a deployment (for example, add a column first, remove the old one in a later release). That's good practice anyway.

## Alternatives considered

- **Migrate when the API starts:** the simplest, but the API and Worker would race, and the API would need schema-changing rights.
- **Generated SQL scripts run by hand:** easy to forget a step, and goes against "only through EF Core migrations" in the standards.
- **A separate migration tool** (such as Flyway or Liquibase): another language and tool to learn, when EF Core already writes and tracks the migrations.

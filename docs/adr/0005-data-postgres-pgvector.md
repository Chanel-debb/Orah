# ADR 0005: PostgreSQL with pgvector for data and memory

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Orah stores two kinds of data:

1. **Regular data:** users, settings, connected accounts, permissions, the activity log, schedules and check-ins.
2. **Memory:** what Deb remembers about you, searched by meaning ("what did I say about my gym goals?"), which needs vector embeddings.

## Decision

Use **PostgreSQL** for everything, with the **pgvector** extension for Deb's memory embeddings.

## Consequences

- Good: one database to run, back up and secure, instead of a separate vector database.
- Good: Deborah already knows PostgreSQL, so the new learning is focused on embeddings and vector search.
- Good: PostgreSQL row-level security can help wall off each user's data for the hosted version (see ADR 0002).
- Good: available as a managed service on AWS.
- Cost: at very large scale, a dedicated vector database may perform better. Memory access goes through an adapter (ADR 0007), so it can be swapped if needed.

## Alternatives considered

- **A dedicated vector database (for example Pinecone or Qdrant) plus PostgreSQL:** more moving parts and cost for no real gain at our scale.
- **SQLite for self-hosted:** simpler for tiny installs, but two database engines doubles testing. Can be revisited later.

# ADR 0007: Ports and adapters (hexagonal) architecture, as a modular monolith

- **Status:** Accepted (details in the architecture step)
- **Date:** 2026-12-10

## Context

Orah talks to many outside things that will change over the years: AI models, voice services, music services, calendars, chat apps, cloud providers and, one day, hardware. If the core logic is tangled up with any of them, every change becomes a rewrite.

## Decision

1. **Ports and adapters.** Orah's core (the domain: Deb's behavior, memory rules, permissions, check-ins, scheduling) knows nothing about specific outside services. It defines **ports** (interfaces), and each outside service is an **adapter** that implements one. Examples:
   - Model provider (Claude, OpenAI, a local model)
   - Speech to text and text to speech
   - Music (Spotify, later others)
   - Calendar (Google, later others)
   - Channels (the Orah app API, later WhatsApp and devices)
   - Memory store, secrets, auth
2. **Modular monolith.** One deployable backend with clearly separated modules, not microservices. Simpler to run, test and debug for a small team, and modules can be split out later if ever needed.
3. **Tools via MCP** where it fits, so tools can be shared with the wider ecosystem.

## Consequences

- Good: swapping a model, voice or music service means writing one adapter, not touching the core.
- Good: the core is easy to test with fake adapters.
- Good: contributors can add adapters without understanding the whole system.
- Good: a future device or robot is just another channel adapter.
- Cost: more interfaces and a bit more structure up front.
- Rule: the core never references an adapter project. Dependencies point inward only. This is checked in code review and, ideally, by an automated architecture test.

## Alternatives considered

- **Layered "just call the API" design:** faster to start, but couples the core to vendors.
- **Microservices:** far too much operational overhead for a solo developer.

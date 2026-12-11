# ADR 0015: AI models for Deb

- **Status:** Accepted (chat model pending the latency test)
- **Date:** 2026-12-10

## Context

Deb's personality is the product: reading your mood, knowing when to hype and when to be gentle, flowing naturally in conversation, and handling serious moments with care. That needs a strong model. But Deb also does a lot of background work (saving memories, nightly summaries, hype lines) where speed and cost matter more than depth. And voice replies have a target of starting within about 3 seconds ([overview](../03-architecture/overview.md#performance-goals)).

Note: the author of this ADR's draft is Claude, made by Anthropic. The model sits behind a swappable adapter ([ADR 0007](0007-ports-and-adapters.md)), so other providers can be tested against Deb's evals and switched in by configuration.

## Decision

| Job | Model | Why |
|-----|-------|-----|
| **Chatting with you** | **Claude Opus 5.5** (default) | Best quality for personality, mood and safety |
| **Background work:** memory extraction, chat summaries, hype lines | **Claude Haiku 5.5** | Fast and very cheap |
| **Fallback for chat** | **Claude Sonnet 5.5** | If Opus misses the voice latency target |
| **Later:** private, offline mode | Local model via Ollama | Runs on your own machine |

- Models are chosen by **configuration**, per job, not hard-coded.
- The **voice prototype measures latency** with Opus. If Deb's voice can't start within about 3 seconds, chat falls back to Sonnet 5.5.
- **Deb's evals** (personality, mood, memory rules, safety) run against each candidate model before any switch.
- **Prompt caching** is used for Deb's stable instructions to cut cost.

### Web search
The .NET Anthropic client in Microsoft Agent Framework doesn't support Claude's built-in web search today. So **web search is Orah's own tool behind a search adapter**, chosen separately. This also keeps search swappable.

## Pricing at the time of writing (USD per million tokens)

| Model | Input | Output | Cache hit |
|-------|-------|--------|-----------|
| Opus 5.5 | $4 | $20 | $0.20 |
| Sonnet 5.5 | $2 | $10 | $0.10 |
| Haiku 5.5 (prompts up to 100k tokens) | $0.10 | $0.50 | $0.01 |

Rough personal cost at about 50 messages a day: **$10 to $30 a month** for chat on Opus with caching, plus about $1 for background work. Voice and search costs are separate (later ADRs).

## Consequences

- Good: the best possible Deb from day one.
- Good: background work stays cheap and fast.
- Cost: Opus is about 2x Sonnet's price. Fine for personal use; the hosted version will need its own cost model (and possibly different defaults per plan).
- Risk: latency. Mitigated by the prototype test and the Sonnet fallback.

## Alternatives considered

- **Sonnet 5.5 for chat:** half the price and likely faster. Kept as the fallback.
- **Haiku 5.5 for everything:** about 20x cheaper than Sonnet, but likely too shallow for Deb's emotional range. Evals can revisit this.
- **OpenAI or other providers:** fully supported by Agent Framework and can be added as adapters later for comparison.
